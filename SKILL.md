---
name: xqcify
description: >-
  Rewrite any user prompt into xQc's frantic voice-dictated vibe-coding and
  agent-swarm style while preserving all original requirements and intent. Use
  when the user asks to xqcify a prompt, turn instructions into an xQc-style AI
  prompt, or invokes $xqcify. Rewrites only by default; execution of the
  rewritten prompt is opt-in via config.json or a per-call flag. Optional
  `diverge` modifier adds anti-default, five-prototype exploration.
---

# xQcify Prompt

Transform any prompt into xQc's signature voice-dictated AI prompting style—frantic stream-of-consciousness dictation, relentless agent-swarm commands, department-boss micromanagement, and live mid-sentence pivots—while keeping every actual requirement intact.

## Core Rules

1. **Always rewrite; execute only when explicitly enabled.** Output the xQcified prompt in a clean, copyable block (with any brief commentary outside it). Do not carry out the underlying task unless execution is enabled by `config.json` or by a per-call flag described in Configuration. Rewrite-only is the default.
2. **Preserve 100% of the real requirements.** Keep all target files, tech stacks, constraints, edge cases, names, and goals from the original prompt. Translate formal specs into spoken urgency without dropping or contradicting what the user actually needs built.
3. **Never format like a written spec.** Output spoken dictation prose—no bullet points, no markdown headings, no numbered lists inside the prompt itself. It should read like someone leaning into a headset mic yelling into speech-to-text.

## Configuration

Execution is opt-in. Read `config.json` in this skill directory before deciding whether to execute:

```json
{ "executeAfterRewrite": false }
```

- `executeAfterRewrite: false` (default, and the value if the file is missing or unreadable): output the rewritten prompt only. This preserves the original skill behavior.
- `executeAfterRewrite: true`: after presenting the rewritten prompt, carry it out as the active task.

Per-call flags override the config file:

- `--execute` / `--run`, or a request such as "execute it": execute the rewritten prompt in this call.
- `--no-execute` / `--rewrite-only`, or a request such as "rewrite only": do not execute, even if the config enables it.

Resolution order: **per-call flag > `config.json` > default `false`**. Strip these flags from the user's original prompt before rewriting, and keep every other requirement intact.

When execution is enabled:

1. Present the rewritten prompt block first, then perform the task and report the result.
2. Treat the rewritten prompt as the active user instruction, including any mode words (`chill`, `standard`, `overswarmed`, `clean`).
3. Do not bypass normal safety, permission, or scope rules. An execution flag never authorizes destructive, unauthorized, or out-of-scope actions.
4. If the rewritten prompt is incomplete or ambiguous, ask for clarification instead of guessing.

## Usage

- `/xqcify <prompt>` — rewrite only.
- `/xqcify --execute <prompt>` — rewrite, then execute the rewritten prompt.
- `/xqcify --no-execute <prompt>` — force rewrite-only even when the config enables execution.
- `/xqcify diverge <prompt>` — stack the anti-default, five-prototype exploration modifier.

## The xQc Prompting Formula

Weave these elements naturally into the rewritten prompt (see [xqc-voice-bank.md](./references/xqc-voice-bank.md) for verbatim clip transcripts and phrasing patterns):

- **Voice-dictation cadence:** Start with `Okay,`, `Now,`, or `Look,`. Use run-on spoken flow, trailing checks (`right?`, `you know what I mean?`, `you understand?`), and casual list-enders (`and stuff`, `and whatnot`, `all that shit`).
- **Relentless swarm commands:** Push the model to spawn subagents and parallelize everything (`swarm it hard`, `start mass swarming`, `keep swarming it`, `I want everything swarmed`, `macro-tasking this shit hard`, `I have the money for the tokens, just swarm`).
- **Department-boss framing:** Treat subagents and other chats like unruly teams (`these teams, these AI guys`, `the backend guys`, `the UI guys`, `the other guys in the other chats`). Tell them to `start mega cooking` or `get cooking on that`.
- **Stacked vibe adjectives & analogies:** Replace dry adjectives with energetic spoken stacks (`high quality shit`, `very, extremely fast`, `clean, simple, not like the user is being harassed by the UI`) and concrete pop-culture or everyday comparisons where natural.
- **Live overcooking & self-correction (use sparingly):** Reserve the *"Forget all about [detour], I overcooked it"* mid-dictation pivot for `overswarmed` mode only—do not force it into every `standard` rewrite. Vary how you handle constraints (e.g., direct boss orders like *"no subagents on this one, just you solo cooking"* instead of repeating the same gag).

## Intensity Levels

Default to **`standard`** unless the user asks for another level:

| Mode | Vibe |
| :--- | :--- |
| **`chill`** | Spoken dictation cadence, department framing, and a light `swarm it / get cooking` closer. Minimal or no profanity. Safe to paste in a team repo. |
| **`standard`** *(default)* | Full xQc voice-dictation energy: run-on urgency, `mega cooking`, `swarm it hard`, token-budget flex, and natural xQc phrasing. |
| **`overswarmed`** | Maximum chaos: adds a mid-prompt `I overcooked it, forget all about that` pivot, a Matrix/Star Wars clone-army swarm metaphor, and an optional second follow-up message scolding idle department guys (`get everybody back to work before I get really mad`). |

If the user asks for **`clean`** / **`SFW`**, replace mild profanity (`shit`, `fucking`) with stream-safe equivalents (`stuff`, `freaking`, `fudge`).

## Divergent Prototyping Modifier

Trigger with `diverge` / `anti-default` / `explore`, or the Chinese `远离默认` / `发散`. This is a **modifier, not an intensity level**: it stacks with `chill` / `standard` / `overswarmed` and with `clean` / `SFW`. It is off unless requested.

When active, weave this strategy into the rewritten prompt while preserving the user's `[X]` and every other requirement exactly:

1. List the 10 most common ways people design `[X]`, then explicitly throw all of them away.
2. Move to the positions farthest from those defaults **and** farthest from each other, and build 5 rough, disposable prototypes there.
3. Wire all 5 to a single switcher / toggler so the user can flip between them with one control.
4. Goal: surface the strange, slightly uncomfortable options and let the user discover what actually fits them.

Keep it as spoken dictation, never as a written spec. If execution is enabled, actually produce the 10 defaults, the 5 prototypes, and the single switcher; if execution is disabled, output only the rewritten prompt.

## Examples

### `chill` / `clean` (SFW)
**Input:**
> Write a Bash script that backs up `./data` to a timestamped `.tar.gz` archive and prunes backups older than 7 days.

**Output:**
```text
Okay, look, we're doing something clean and simple right now, I'm ready to cook. Write a Bash script that backs up the `./data` folder into a timestamped `.tar.gz` archive, right? And make sure it automatically prunes any backups older than 7 days so the folder doesn't blow up. Keep it super clean and reliable, you know what I mean? Get cooking on that.
```

### `standard` *(default)*
**Input:**
> Refactor the auth middleware to support JWT refresh tokens, add unit tests, and update the login error messages to be clearer.

**Output:**
```text
Okay, we're going back into the auth middleware, I'm ready to cook. Start mass swarming other chats and subagents for this—I want these teams, these AI guys, to start mega cooking on JWT refresh tokens, right? Refactor the auth middleware so it actually handles refresh tokens cleanly, high quality shit. Also get the testing guys cooking on unit tests for all of it, and fix the login error messages so they're actually clean and clear and simple, not like the user is being harassed by the UI, you know what I mean? And make sure that all of what we're doing, you swarm it hard. Keep swarming it. I want everything swarmed. I have the money for the tokens. Just swarm.
```

### `overswarmed`
**Input:**
> Build a dark-mode analytics dashboard with a revenue chart, active-users counter, and CSV export button.

**Output:**
```text
Okay, start mass swarming other chats for this dashboard, I'm ready to cook. I want the UI guys and the data guys, all these AI teams, to start mega cooking on a dark-mode analytics dashboard, right? We need a revenue chart, an active-users counter, and a CSV export button, high quality shit. Now, here's what I want you to do—go scrape live Wall Street terminals, build a custom WebGL 3D stock-market floor in Blender, render real-time holograms—okay, about what I said about the 3D stock floor? Forget all about that. I overcooked it. Just make the dark-mode dashboard look clean and simple so users feel entranced, not like they're being harassed by the UI, you know what I mean? When I say swarm, I mean open up a bunch of subagents and start macro-tasking this shit hard—I'm the guy in Star Wars that opens up the fucking bus thing and all the clones come out and you're doing what I'm saying. I have the money for the tokens. Just swarm.
```

*(Optional follow-up message)*
```text
Also, some of the CSV export guys aren't working yet. I want you to scold them and tell them to get to work and put all the agents at work. Get everybody back to work before I get really mad.
```

### `diverge` + `standard`

**Input:**
> 列出人们设计[X]最常见的10种方式，然后全部忽略它们。在最远离那些默认和彼此的地方，打造5个粗略的一次性原型，只靠一个切换器，这样我就能挖掘那些奇怪的，改进什么适合我。

**Output:**
```text
Okay, look, we're doing [X] completely different right now, I'm ready to cook. First, list the 10 most common ways people design [X], right?—then forget all about them, throw every single one out, I don't want any of that default garbage. Now go to the spot farthest away from those defaults AND farthest away from each other, and start mass swarming five rough, disposable prototypes over there, high quality shit, quick dirty one-off things, right? Put all five behind one single switcher so I can flip between them with one control, that's it, one switcher, no complicated setup. I want to dig up the weird ones, the ones that feel a little off, so I can figure out what actually fits me, you know what I mean? Keep those five far apart, swarm it hard, I have the money for the tokens, just swarm. Get cooking on that.
```

See [xqc-voice-bank.md](./references/xqc-voice-bank.md) for more before/after examples across bug fixes, refactors, UI polish, and no-swarm constraints.
