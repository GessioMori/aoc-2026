#!/usr/bin/env python3
"""Fetch an Advent of Code puzzle page and turn its examples into src/Tests/test-NN.txt.

Commands:
  show  <day> [--refresh] [--html FILE]
      Print the puzzle text with example blocks numbered ([[BLOCK n]]), inline code
      spans numbered (⟦cN:text⟧) and highlighted values marked with «...».
      Nothing is written except the page cache.
  build <day> --spec JSON [--force] [--html FILE] [--out FILE]
      Write the test file. JSON is a list of tests, e.g.
      '[{"block": 0, "A": "142", "B": "281"}, {"code": 7, "A": "16"}]'
      Each test names one input: a block ("block": n) or an inline code span ("code": n).
      Inputs are copied verbatim from the page; answers are taken as given.

Paths are resolved from the repo (src/*.csproj). The year is read from src/Consts.cs,
the session cookie from src/ProgramUtils/session-cookie.txt, the User-Agent from
src/AocClient/AocHttpClient.cs (override with AOC_USER_AGENT). Pages are cached in
src/ProgramUtils/aoc-pages/ (gitignored).
"""

import argparse
import datetime as dt
import json
import os
import re
import shutil
import sys
import urllib.error
import urllib.request
from html.parser import HTMLParser
from pathlib import Path

SEPARATOR = "================================"
KEYWORDS = ("TestNumber=", "AnswerA=", "AnswerB=", "Input=")


def fail(msg: str) -> None:
    print(f"ERROR: {msg}", file=sys.stderr)
    sys.exit(1)


def find_src() -> Path:
    candidates = [Path(__file__).resolve().parents[4], Path.cwd(), *Path.cwd().parents]
    for base in candidates:
        for src in (base / "src", base):
            if any(src.glob("*.csproj")) and (src / "Consts.cs").exists():
                return src
    fail("could not find the project folder (src/*.csproj + Consts.cs)")


def read_year(src: Path) -> int:
    m = re.search(r"year\s*=\s*(\d{4})", (src / "Consts.cs").read_text(encoding="utf-8-sig"))
    if not m:
        fail("could not read the year from src/Consts.cs")
    return int(m.group(1))


def user_agent(src: Path) -> str:
    if os.environ.get("AOC_USER_AGENT"):
        return os.environ["AOC_USER_AGENT"]
    client = src / "AocClient" / "AocHttpClient.cs"
    if client.exists():
        m = re.search(r'UserAgent\.ParseAdd\("([^"]+)"\)', client.read_text(encoding="utf-8-sig"))
        if m:
            return m.group(1)
    return "aoc-toolbox-example-fetcher"


def session_cookie(src: Path) -> str | None:
    path = src / "ProgramUtils" / "session-cookie.txt"
    if path.exists():
        value = path.read_text(encoding="utf-8").strip()
        return value or None
    return None


def is_logged_in(html: str) -> bool:
    return '<div class="user">' in html


def load_page(src: Path, day: int, refresh: bool, html_file: str | None) -> str:
    if html_file:
        return Path(html_file).read_text(encoding="utf-8")

    year = read_year(src)
    unlock = dt.datetime(year, 12, day, 5, 0, tzinfo=dt.timezone.utc)  # midnight US Eastern
    if dt.datetime.now(dt.timezone.utc) < unlock:
        fail(f"day {day} of {year} unlocks at {unlock.isoformat()} — not fetching before that")

    cache = src / "ProgramUtils" / "aoc-pages" / f"day-{day:02d}.html"
    cookie = session_cookie(src)

    if cache.exists() and not refresh:
        cached = cache.read_text(encoding="utf-8")
        # A page cached while logged out is missing Part 2; refetch once a cookie exists.
        if is_logged_in(cached) or not cookie:
            print(f"(using cached page {cache.relative_to(src.parent)}; pass --refresh to refetch)\n")
            return cached

    request = urllib.request.Request(
        f"https://adventofcode.com/{year}/day/{day}",
        headers={"User-Agent": user_agent(src), **({"Cookie": f"session={cookie}"} if cookie else {})},
    )
    try:
        with urllib.request.urlopen(request, timeout=20) as response:
            html = response.read().decode("utf-8")
    except urllib.error.HTTPError as e:
        fail(f"HTTP {e.code} fetching day {day}: {e.read().decode('utf-8', 'replace')[:300].strip()}")
    except urllib.error.URLError as e:
        fail(f"network error fetching day {day}: {e.reason}")

    cache.parent.mkdir(parents=True, exist_ok=True)
    cache.write_text(html, encoding="utf-8")
    return html


class PuzzleParser(HTMLParser):
    """Collects the day-desc articles as text, numbering <pre> blocks and inline <code> spans
    and marking highlighted values.

    An inline <code> span (outside <pre>) is numbered only if some of its text is not
    highlighted; a fully highlighted span (<code><em>16</em></code>) is an answer and is
    shown as «16» as before.
    """

    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.parts: list[str] = []
        self.blocks: list[dict] = []
        self.codes: list[dict] = []
        self.in_article = False
        self.in_pre = False
        self.code_depth = 0
        self.em_depth = 0
        self.mark_open = False
        self.buf: list[str] = []
        self.block_buf: list[str] = []
        # Inline code span being collected: its display text (with « » marks), its raw text,
        # and whether any of it is outside <em>.
        self.span_buf: list[str] | None = None
        self.span_raw: list[str] = []
        self.span_plain = False

    def _out(self) -> list[str]:
        return self.span_buf if self.span_buf is not None else self.buf

    def _highlighted(self) -> bool:
        return self.code_depth > 0 and self.em_depth > 0

    def _sync_mark(self) -> None:
        if self.mark_open and not self._highlighted():
            self._out().append("»")
            self.mark_open = False

    def handle_starttag(self, tag, attrs):
        if tag == "article" and ("class", "day-desc") in attrs:
            self.in_article = True
            self.buf = []
            return
        if not self.in_article:
            return
        if tag == "pre":
            self.in_pre = True
            self.block_buf = []
        elif tag == "code":
            self.code_depth += 1
            if self.code_depth == 1 and not self.in_pre:
                self.span_buf, self.span_raw, self.span_plain = [], [], False
        elif tag == "em":
            self.em_depth += 1
        elif tag == "li" and not self.in_pre:
            self.buf.append("\n- ")

    def handle_endtag(self, tag):
        if not self.in_article:
            return
        if tag == "article":
            self._sync_mark()
            self.parts.append(re.sub(r"\n{3,}", "\n\n", "".join(self.buf)).strip())
            self.in_article = False
        elif tag == "pre":
            self.in_pre = False
            text = "".join(self.block_buf).strip("\n")
            index = len(self.blocks)
            self.blocks.append({"index": index, "part": len(self.parts) + 1, "text": text})
            self.buf.append(f"\n[[BLOCK {index}]]\n{text}\n[[/BLOCK {index}]]\n")
        elif tag == "code":
            self.code_depth = max(0, self.code_depth - 1)
            self._sync_mark()
            if self.code_depth == 0 and self.span_buf is not None:
                self._end_span()
        elif tag == "em":
            self.em_depth = max(0, self.em_depth - 1)
            self._sync_mark()
        elif tag in ("p", "h2", "ul") and not self.in_pre:
            self.buf.append("\n\n")

    def _end_span(self) -> None:
        display, raw = "".join(self.span_buf), "".join(self.span_raw)
        self.span_buf = None
        if self.span_plain:
            index = len(self.codes)
            self.codes.append({"index": index, "part": len(self.parts) + 1, "text": raw})
            self.buf.append(f"⟦c{index}:{display}⟧")
        else:
            self.buf.append(display)

    def handle_data(self, data):
        if not self.in_article:
            return
        if self.in_pre:
            self.block_buf.append(data)
            return
        out = self._out()
        if self.span_buf is not None:
            self.span_raw.append(data)
            if not self._highlighted() and data.strip():
                self.span_plain = True
        if self._highlighted() and not self.mark_open:
            out.append("«")
            self.mark_open = True
        out.append(data)


def parse(html: str) -> PuzzleParser:
    parser = PuzzleParser()
    parser.feed(html)
    if not parser.parts:
        fail("no puzzle text found on the page (wrong day, or the page format changed)")
    return parser


def cmd_show(args, src: Path) -> None:
    html = load_page(src, args.day, args.refresh, args.html)
    parser = parse(html)

    print(f"Logged in: {'yes' if is_logged_in(html) else 'no'} | parts visible: {len(parser.parts)}")
    if len(parser.parts) < 2:
        print("Part 2 is not visible (not logged in, or Part 1 not solved yet).")
    print()
    for number, text in enumerate(parser.parts, start=1):
        print(f"==================== PART {number} ====================\n")
        print(text)
        print()


def is_template_only(content: str) -> bool:
    for line in content.splitlines():
        stripped = line.strip()
        if not stripped or stripped == "[Empty]" or stripped.isdigit():
            continue
        if stripped in KEYWORDS or set(stripped) == {"="}:
            continue
        return False
    return True


def cmd_build(args, src: Path) -> None:
    try:
        spec = json.loads(args.spec)
    except json.JSONDecodeError as e:
        fail(f"--spec is not valid JSON: {e}")
    if not isinstance(spec, list) or not spec:
        fail("--spec must be a non-empty JSON list")

    parser = parse(load_page(src, args.day, False, args.html))

    chunks = []
    for number, test in enumerate(spec, start=1):
        if not isinstance(test, dict) or set(test) - {"block", "code", "A", "B"}:
            fail(f"test #{number}: only the keys block, code, A and B are allowed")
        if ("block" in test) == ("code" in test):
            fail(f"test #{number}: give exactly one input source, block or code")
        kind = "block" if "block" in test else "code"
        source = parser.blocks if kind == "block" else parser.codes
        index = test[kind]
        if not source:
            fail(f"test #{number}: the page has no {kind}s")
        if isinstance(index, bool) or not isinstance(index, int) or not 0 <= index < len(source):
            fail(f"test #{number}: {kind} must be an index from 0 to {len(source) - 1}")
        label = f"block {index}" if kind == "block" else f"code c{index}"

        answers = {}
        for part in ("A", "B"):
            value = test.get(part)
            if value is None:
                answers[part] = "[Empty]"
                continue
            value = str(value).strip()
            if not value or "\n" in value:
                fail(f"test #{number}: answer {part} must be a single non-empty line")
            answers[part] = value
        if answers["A"] == "[Empty]" and answers["B"] == "[Empty]":
            fail(f"test #{number}: needs at least one answer (A or B)")

        text = source[index]["text"]
        if not text.strip():
            fail(f"test #{number}: {label} is empty")
        for line in text.splitlines():
            if line.strip() == SEPARATOR or any(k in line for k in KEYWORDS):
                fail(f"test #{number}: {label} has a line the test parser would misread: {line!r}")

        chunks.append(
            f"TestNumber=\n{number}\nAnswerA=\n{answers['A']}\nAnswerB=\n{answers['B']}\n"
            f"Input=\n{text}\n\n{SEPARATOR}\n"
        )

    out = Path(args.out) if args.out else src / "Tests" / f"test-{args.day:02d}.txt"
    if out.exists() and not is_template_only(out.read_text(encoding="utf-8-sig")):
        if not args.force:
            fail(f"{out} already has test data. Re-run with --force to replace it (a backup is kept).")
        backup = src / "ProgramUtils" / "test-backups" / f"{out.name}.{dt.datetime.now():%Y%m%d-%H%M%S}"
        backup.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(out, backup)
        print(f"Backup of the previous file: {backup}")

    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text("\n".join(chunks), encoding="utf-8")
    print(f"Wrote {len(chunks)} test(s) to {out}")
    for number, test in enumerate(spec, start=1):
        label = f"block {test['block']}" if "block" in test else f"code c{test['code']}"
        print(f"  Test #{number}: {label}, A={test.get('A', '[Empty]')}, B={test.get('B', '[Empty]')}")


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="command", required=True)

    show = sub.add_parser("show")
    show.add_argument("day", type=int)
    show.add_argument("--refresh", action="store_true")
    show.add_argument("--html")

    build = sub.add_parser("build")
    build.add_argument("day", type=int)
    build.add_argument("--spec", required=True)
    build.add_argument("--force", action="store_true")
    build.add_argument("--html")
    build.add_argument("--out")

    args = ap.parse_args()
    if not 1 <= args.day <= 25:
        fail("day must be between 1 and 25")

    src = find_src()
    cmd_show(args, src) if args.command == "show" else cmd_build(args, src)


if __name__ == "__main__":
    main()
