---
name: aoc-tests
description: Build src/Tests/test-NN.txt for an Advent of Code day from the examples on that day's puzzle page. Use when the user asks to get, fetch, build or update the test cases/examples for a day. Only reads the page and copies its examples and stated answers; never writes or changes solution code.
argument-hint: <day>
allowed-tools: Bash(python3 .claude/skills/aoc-tests/scripts/aoc_examples.py:*), Read
---

# AoC test cases from the puzzle page

Day requested: `$ARGUMENTS`. If it is empty, ask the user which day.

Your job is **transcription, not solving**: find the example inputs on the puzzle page and the answers the page itself states for them, and write them to the test file with the script. All commands run from the repo root.

## Hard rules

- **Never compute, derive, guess or "check" an answer.** Use only values the puzzle text explicitly states as the example's answer to the question the part asks. If the text does not state it, leave that answer out.
- **Never write or edit code**: no solution files, no helper scripts, no inline Python/C#, no edits to the toolbox. The only file that changes is `src/Tests/test-NN.txt`, and only through the script's `build` command. Never edit the test file by hand.
- **Never retype an example input.** Inputs are copied by the script from the page's numbered blocks or numbered inline code spans.
- If the script fails (network, cookie, unlock time, a guard), report its error and stop. Do not work around it.
- Fetch politely: `show` caches the page. Use `--refresh` only when Part 2 is missing from the cache and the user says they have solved Part 1.

## Steps

1. **Read the page**

   ```bash
   python3 .claude/skills/aoc-tests/scripts/aoc_examples.py show <day>
   ```

   The output is the puzzle text per part. Example blocks appear as `[[BLOCK n]] ... [[/BLOCK n]]`, inline code spans in the text appear as `⟦cN:text⟧`, and values the page highlights appear as `«value»`. The first line says whether you're logged in and how many parts are visible.

2. **Map examples to answers** by reading the text:
   - The answer for a part is the highlighted value in the sentence that answers **that part's final question** for a given example (usually "In this example, … «X»" or "… the total is «X»" near the end of the part). Intermediate highlights (step-by-step values, partial sums, positions) are **not** answers.
   - Not every block is an input. Blocks that show intermediate states, diagrams or explanations are not test inputs. Use a block only if the text presents it as an example input.
   - Some examples are written inline in a sentence instead of in a block (e.g. "A robot with program ⟦c12:roygbv⟧ would travel … «11»"). Use the code span `cN` as the input then. Most code spans are not inputs (single letters, symbols, numbers mentioned in the explanation): use one only if the text presents it as a complete example input. If an example exists both as a block and inline, use the block.
   - Part 2 often reuses Part 1's example with a new answer. Then it's the **same test** with both `A` and `B`. A new example in Part 2 becomes a new test with only `B`.
   - Several examples for one part become several tests, in page order.
   - If an example uses different parameters from the real puzzle (e.g. "after 6 steps" vs 64, or a smaller grid size), still record it, but flag it in the report: the test file can't hold parameters, so the user's solution has to handle it.

3. **Write the file**

   ```bash
   python3 .claude/skills/aoc-tests/scripts/aoc_examples.py build <day> --spec '[{"block": 0, "A": "142", "B": "281"}, {"code": 12, "A": "11"}, {"block": 3, "B": "17"}]'
   ```

   - Each object is one test with exactly one input: `block` is a block index, or `code` is an inline code span index (the `N` of `⟦cN:…⟧`). `A`/`B` are answers as strings, and you leave a key out when the page gives no answer.
   - The script refuses to replace a test file that already has data. If the user wants to replace it (e.g. adding Part 2 later), re-run with `--force`. Include the Part 1 answers again, since the whole file is rewritten. A backup goes to `src/ProgramUtils/test-backups/`.
   - If `build` rejects an input (a line the test parser would misread), report it. Don't change the input.

4. **Report** briefly:
   - a table: test #, input (block n or code cN), A, B
   - for each answer, the short sentence from the page that states it (quoted)
   - anything not captured and why: Part 2 not visible yet, a part with no stated example answer, different example parameters, rejected inputs
   - if `src/Solutions/SolutionNN.cs` doesn't exist, mention that Test mode only lists days that also have a solution. Running **Init** in the app creates it and keeps this test file.
