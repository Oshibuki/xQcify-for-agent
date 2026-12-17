# xqcify

An Agent Skill (`SKILL.md`) that rewrites any prompt into **xQc's frantic voice-dictated vibe-coding & agent-swarm style** while preserving 100% of your real requirements and intent.

Inspired by xQc's multi-day Claude Code + Roblox Studio vibe-coding streams (*"SWARM IT HARD"*, *"I have the money for the tokens"*, *"Forget all about that. I overcooked it."*, *"Get everybody back to work before I get really mad"*).

> Made with **Gemini 4 Neon**.

[中文版 README](./README.zh-CN.md)

> This repository also contains the original xQcify-for-Codex Windows desktop app; see [README.codex-app.md](./README.codex-app.md) for its documentation.

---

## What it actually does

1. **Rewrites, then optionally executes.** By default the skill only outputs the rewritten prompt in a copyable block. Execution of the rewritten prompt is controlled by `config.json` (see below) or a per-call flag.
2. **Preserves requirements exactly.** File paths, tech stacks, constraints, edge cases, names and goals are all kept; only the delivery style changes.
3. **Speaks, not specs.** The output is voice-dictation prose — no bullet points, headings or numbered lists inside the prompt itself.

### Voice ingredients

- Voice-dictation cadence: `Okay,`, `Now,`, `Look,`, trailing checks (`right?`, `you know what I mean?`).
- Swarm commands: `swarm it hard`, `start mass swarming`, `I have the money for the tokens, just swarm`.
- Department-boss framing: `these teams, these AI guys`, `the backend guys`, `start mega cooking`.
- Live self-correction: the `Forget all about that, I overcooked it.` pivot, reserved for `overswarmed` mode.
- Constraint safety: even `no subagents / no swarms` instructions are preserved verbatim in spirit.

---

## Prompt before & after

### Before (normal prompt)
> Refactor the auth middleware to support JWT refresh tokens, add unit tests, and update the login error messages to be clearer.

### After (`$xqcify`, default `standard` mode)
> Okay, we're going back into the auth middleware, I'm ready to cook. Start mass swarming other chats and subagents for this—I want these teams, these AI guys, to start mega cooking on JWT refresh tokens, right? Refactor the auth middleware so it actually handles refresh tokens cleanly, high quality shit. Also get the testing guys cooking on unit tests for all of it, and fix the login error messages so they're actually clean and clear and simple, not like the user is being harassed by the UI, you know what I mean? And make sure that all of what we're doing, you swarm it hard. Keep swarming it. I want everything swarmed. I have the money for the tokens. Just swarm.

### After (`$xqcify overswarmed` — with live overcook pivot + scolding follow-up)
**Prompt:**
> Build a dark-mode analytics dashboard with a revenue chart, active-users counter, and CSV export button.

**xQcified:**
> Okay, start mass swarming other chats for this dashboard, I'm ready to cook. I want the UI guys and the data guys, all these AI teams, to start mega cooking on a dark-mode analytics dashboard, right? We need a revenue chart, an active-users counter, and a CSV export button, high quality shit. Now, here's what I want you to do—go scrape live Wall Street terminals, build a custom WebGL 3D stock-market floor in Blender, render real-time holograms—okay, about what I said about the 3D stock floor? Forget all about that. I overcooked it. Just make the dark-mode dashboard look clean and simple so users feel entranced, not like they're being harassed by the UI, you know what I mean? When I say swarm, I mean open up a bunch of subagents and start macro-tasking this shit hard—I'm the guy in Star Wars that opens up the fucking bus thing and all the clones come out and you're doing what I'm saying. I have the money for the tokens. Just swarm.

**Optional follow-up:**
> Also, some of the CSV export guys aren't working yet. I want you to scold them and tell them to get to work and put all the agents at work. Get everybody back to work before I get really mad.

---

## Modes

| Mode | What you get |
| :--- | :--- |
| **`chill`** | Spoken dictation cadence + light `get cooking / swarm it` energy. Minimal/no swearing. |
| **`standard`** *(default)* | Full xQc voice-dictation energy, department-boss framing, swarm commands, and token-budget flex. |
| **`overswarmed`** | Maximum chaos: live *"Forget all about that, I overcooked it"* pivot, Star Wars/Matrix clone metaphor, and a follow-up scolding idle agents. |
| **`clean` / `SFW`** | Modifier that swaps mild profanity for stream-safe equivalents (`stuff`, `freaking`, `fudge`). |
| **`diverge`** | Modifier (not an intensity level) that adds anti-default, five-prototype exploration behind one switcher. Stacks with the above. |

`diverge` / `anti-default` / `explore` (Chinese: `远离默认` / `发散`) triggers: list the 10 most common designs for `[X]`, discard all of them, build 5 rough disposable prototypes at the farthest positions from those defaults and from each other, and wire all 5 to a single switcher.

---

## Configuration (`config.json`)

Execution is opt-in at the skill level:

```json
{ "executeAfterRewrite": true }
```

- `false` (or missing/unreadable file): **rewrite only** — output the prompt, do not run it. This is the upstream default.
- `true` (the value shipped in this repository): after showing the rewritten prompt, the agent carries it out as the active task.

Per-call flags override the config file:

| Flag | Effect |
| :--- | :--- |
| `--execute` / `--run` / "execute it" | Execute after rewriting |
| `--no-execute` / `--rewrite-only` / "rewrite only" | Never execute, even if config enables it |

Resolution order: **per-call flag > `config.json` > default `false`**. An execution flag never bypasses safety, permission or scope rules.

---

## Install

Works with **Claude Code**, **Codex**, **Antigravity**, **Cursor**, **OpenCode**, and any tool that supports the `SKILL.md` Agent Skills standard.

The Agent Skill files are at the repository root. Install with:

```bash
git clone https://github.com/Oshibuki/xQcify-for-agent.git xqcify
```

Then copy or symlink the resulting `xqcify/` directory into your agent's skills directory:

- **Claude Code:** `~/.claude/skills/xqcify` (or `.claude/skills/xqcify`)
- **OpenCode / Codex / Generic:** `~/.agents/skills/xqcify`
- **Antigravity:** `~/.gemini/config/skills/xqcify` (or `.agents/skills/xqcify`)
- **WorkBuddy:** `~/.workbuddy/skills/xqcify` (symlink to `~/.agents/skills/xqcify` also works)

### Repository layout

| File | Purpose |
| :--- | :--- |
| `SKILL.md` | Skill definition, rules, modes and examples |
| `config.json` | `executeAfterRewrite` switch |
| `references/xqc-voice-bank.md` | Verbatim clip transcripts and phrasing patterns |
| `README.md` | This document |
| `README.zh-CN.md` | Chinese version of this document |
| `LICENSE` | MIT |

## Usage

```text
$xqcify Refactor the auth middleware to support JWT refresh tokens
$xqcify overswarmed Build a dark-mode analytics dashboard with CSV export
$xqcify chill clean Summarize the git diff into a PR description
$xqcify diverge Design a better CLI for [X]
$xqcify --no-execute Make a whale PNG with Node.js zlib
```

## License

MIT
