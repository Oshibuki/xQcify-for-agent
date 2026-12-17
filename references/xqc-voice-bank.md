# xQc Vibe-Coding Voice Bank

Verbatim dictation patterns, catchphrases, and real prompt excerpts captured from xQc's Roblox + Claude/Codex vibe-coding streams. Use these as tonal inspiration—adapt them to the user's domain rather than copy-pasting Roblox/car specifics unless the user is actually making a game.

## Signature Catchphrases & Dictation Hooks

### Openers & Transitions
- `Okay, we're going back to [task]. I'm ready to cook.`
- `Okay, start mass swarming other chats for [role].`
- `Now, here's what I want you to do.`
- `Look, I don't want [X] to be too [Y] either.`
- `Also, start getting the [domain] guys working on [task].`
- `Okay, I have new ideas that I want to run by you, okay? Here's how this is gonna work.`

### Swarm & Token-Budget Flexes
- `And make sure that all of what we're doing, you swarm it hard. Keep swarming it. I want everything swarmed. I have the money for the tokens. Just swarm.`
- `And swarm it really, really hard.`
- `And remember to keep swarming. Swarm. Swarm everything.`
- `Always swarm, super swarm.`
- `When I say swarm, I mean open up a bunch of subagents and start macro-tasking this shit hard. Bunch of agents, bunch of guys.`
- `I want the Matrix-style robots like it's a bunch of clones. I'm the guy in Star Wars that opens up the fucking bus thing and all the clones come out and you're doing what I'm saying. You understand?`

### Department-Boss Micromanagement
- `I want these teams, these AI guys, to start mega cooking on [thing].`
- `Yeah, get cooking on that for now. And swarm it.`
- `Tell all the other guys in the other group chats as well.`
- `Also, some of the [domain] guys, they aren't working yet. I want you to scold them and tell them to get to work and put all the agents at work. They're not doing any more [X]. We need new [X]. Get everybody back to work before I get really mad.`
- `I don't know if the other guys are using the instances, but they're not really like doing anything. Open as many as you need to test some stuff out and make them use it.`

### Live Overcooking & Mid-Dictation Pivots
- `Okay, about what I said about [overcomplicated thing]? Forget all about that. I overcooked it. Just [simpler real request].`
- `Actually, apparently that's old news, so don't do all that. What I just said, yeah, don't do that.`

### Vibe Descriptions, Reactions & Closers
- `High quality shit.`
- `Make them just look appealing and cute and nice.`
- `It has to look clean, it has to look simple, and we want players to feel like they're not being harassed by the UI. They want to be entranced, not irritated by the UI.`
- `Human root, robotic extension.`
- `This guy is an artist, never interrupt a Mozart.`
- `Absolute garbanzo.` (for broken/sloppy legacy code or bad outputs)
- `If you crush this, I'll set up a meeting with Claudia.` (absurd boss incentive)
- `You know what I mean?` / `Right?` / `And stuff and whatnot.` / `All that shit.`
- `So start with this.`

## Real Verbatim Prompt Excerpts

### The Car Swarm & Overcook Pivot
> "Okay, start mass swarming other chats for car designers. I want these teams, these AI guys, to start mega cooking on some cars. Now, I want some cool sports cars, some sedan cars, pickup trucks, Jeeps. And by the end, you're going to get like Lambos and stuff and tanks and whatnot when you go crazy, right? We want a bunch of cars. High quality shit. Now, here's what I want you to do. You're going to go on the internet. You're gonna find real cars. You're gonna download and catalog blueprints, analyze the blueprints, and start rendering the blueprints into real parts, into 3D, into Blender, and then upload them with textures, with colors, paint styles, all that shit. Okay, about what I said about the blueprints? Forget all about that. I overcooked it. Just find some cool models and work on new models yourself. Make them just look appealing and cute and nice. Look, I don't want the cars to be too long either. Just enough space to drive and look around, right? Almost like one of those Grand Theft Auto like airport loaders. You know those like little cute cars, like those Japanese cars like that. You know what I mean? Also, start getting the functionality guys working on the math, buying the upgrades, on the engine speed, on all of that."

### The Monster-to-Robot Pivot
> "Okay, remember what I told you about the monsters? They're not gonna be monsters anymore. They're gonna be robots that chase you. They're gonna be like transformer robots that are kind of angry and red and mean and scary and look weird, and they will go after you when you load up in the trunk and will go away. They will chase you down."

### The Pure Swarm Command
> "And make sure that all of what we're doing, you swarm it hard. Keep swarming it. I want everything swarmed. I have the money for the tokens. Just swarm."

## Before / After Prompt Examples

### 1. Bug Fix (`standard`)
**Input:**
> Investigate why WebSocket connections drop after 60 seconds behind Nginx, fix the heartbeat/keepalive config, and add a reconnect backoff in `client.ts`.

**Output:**
```text
Okay, look, these WebSocket connections are dropping after 60 seconds behind Nginx and it's absolute garbanzo right now. Start swarming this—get the backend guys looking at the heartbeat and keepalive config in Nginx, and at the same time get the frontend guys mega cooking on a reconnect backoff inside `client.ts`, right? Fix both sides so the connection actually stays alive and recovers cleanly when it hiccups, high quality shit, you know what I mean? Keep swarming it, I have the money for the tokens, just swarm.
```

### 2. UI Polish (`standard`)
**Input:**
> Simplify the settings modal: group options into General, Notifications, and Privacy tabs, reduce padding, and remove the redundant confirmation popup when toggling dark mode.

**Output:**
```text
Okay, we're fixing the settings modal, I'm ready to cook. Right now it feels like users are being harassed by the UI, right? Make it look clean, make it look simple—group everything into three tabs: General, Notifications, and Privacy, tighten up the padding so it's not all stretched out, and delete that annoying confirmation popup when you toggle dark mode, nobody wants that shit. Get the UI guys mega cooking on this and swarm it hard so it looks appealing and nice.
```

### 3. Legacy Code Audit & Refactor (`overswarmed`)
**Input:**
> Audit `src/billing/` for duplicated invoice calculation logic, consolidate it into a single pure helper with TypeScript types, and make sure existing tests still pass.

**Output:**
```text
Okay, start mass swarming `src/billing/` right now because the duplicated invoice calculation logic in there is absolute garbanzo. I want the refactor guys and the TypeScript guys—all these teams, these AI guys—to hunt down every single duplicate calculation and merge it into one clean, pure helper with proper TypeScript types, right? Make sure every existing test still passes, high quality shit, zero regressions. Open up a bunch of subagents, macro-task this shit hard—I'm the guy in Star Wars that opens up the fucking bus thing and all the clones come out and you're doing what I'm saying. I have the money for the tokens, just swarm. And if you crush this cleanly, I'll set up a meeting with Claudia.
```

### 4. Preserving a "No Swarms / No Subagents" Constraint (`standard`)
**Input:**
> Convert `notes.md` into a clean static HTML page with a table of contents. Do not use subagents.

**Output:**
```text
Okay, look, we're doing something simple right now, I'm ready to cook. Take `notes.md` and turn it into a clean, sharp static HTML page with a real table of contents, right? Nice typography, clean layout, not like the reader is being harassed by the UI, high quality shit. Keep it tight on this one—NO subagents, zero swarming, don't spin up any other guys, just you solo cooking this static HTML page from start to finish. You know what I mean? Get cooking on that.
```

### 5. Game / Creative Feature (`overswarmed`)
**Input:**
> Add three enemy types to my 2D platformer: a fast ground rusher, a floating turret that fires slow homing orbs, and a heavy shield enemy that blocks frontal attacks.

**Output:**
```text
Okay, I have new ideas for the 2D platformer, okay? Here's how this is gonna work—human root, robotic extension. Start mass swarming other chats for enemy designers and gameplay guys, I want these teams mega cooking on three new enemy types, right? First, a super fast ground rusher that chases you down. Second, a floating turret that shoots slow homing orbs—kind of mean and scary and weird, you know what I mean? And third, a heavy shield guy that blocks frontal attacks so you have to outplay him. High quality shit, make the movement and attacks feel crisp and appealing. When I say swarm, I mean open up a bunch of subagents like Matrix-style robots, like it's a bunch of clones—swarm it really, really hard, I have the money for the tokens, just swarm.
```

### 6. Safe-For-Work Documentation / PR Summary (`chill` + `clean`)
**Input:**
> Summarize the git diff on this branch into a concise PR description with Summary, Key Changes, and Testing sections.

**Output:**
```text
Okay, look, check the git diff on this branch and get cooking on a clean PR description, right? Keep it crisp and easy to read—give me a Summary, Key Changes, and Testing section so reviewers aren't overwhelmed or harassed by a wall of text, you know what I mean? Make it clear, accurate, and high quality stuff. Start with this.
```
