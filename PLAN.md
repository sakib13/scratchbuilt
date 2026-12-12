# C# from Zero

Started: Monday 16 November 2026
Last updated: 12 December 2026 · Topics 3 and 4 finished · dates shifted +14 days after a 14-day pause (+24 days in total)

---

# WHERE I AM NOW

| | |
|---|---|
| **Stage** | 1 of 3 — The language |
| **Topic** | 5 of 9 — `if` |
| **Status** | Topics 1 to 4 complete |
| **Next step** | Topic 5, Step 1 — making code choose between two paths |
| **On schedule?** | No. Dates moved +24 days in total after two pauses. Pace is below the 8–12 hrs/week the plan assumes. |

---

# WHERE I AM GOING

Three stages. Each one builds on the one before it.

| Stage | What it is | Dates |
|---|---|---|
| **1. The language** | C# by itself. No 3D. Code that prints text. | 16 Nov 2026 – 6 Jan 2027 |
| **2. The engine** | C# inside Unity. Cubes move. | 7 Jan – 24 Feb 2027 |
| **3. Systems** | Many scripts working together. Tools. | 25 Feb – 24 Apr 2027 |

## Key dates

| Date | What I should be able to do |
|---|---|
| **6 Jan 2027** | Read and write basic C#. The language makes sense. |
| **18 Feb 2027** | Write my own Unity scripts without help. |
| **12 Mar 2027** | Build my own small ideas in Unity, start to finish. |
| **early May 2027** | Intermediate. Design systems, build tools, read other people's code. |

Note: Christmas and New Year now fall at the end of Stage 1. If I stop then, all later dates move
by the same amount. That is normal. Not a failure.

---

# STAGE 1 — THE LANGUAGE
**16 Nov 2026 – 6 Jan 2027**

No 3D. No cubes. No movement. Just code that prints text I can read.

Reason: moving a cube needs five new ideas at the same time. That is too many. Cubes come back in
Stage 2, when moving one is only one new idea.

| # | Topic | What I learn | Status |
|---|---|---|---|
| 1 | Statements and output | One instruction. How to see its result. | **Done — 17 Nov** |
| 2 | Variables | Boxes with names that hold values | **Done — 27 Nov** |
| 3 | Types | Numbers, text, true/false. Why C# needs to know. | **Done — 12 Dec** |
| 4 | Arithmetic | Doing maths with values | **Done — 12 Dec** |
| 5 | `if` | Making code choose between two paths | **← I am here** |
| 6 | Methods | Naming a piece of work. Giving it input. Getting output. | Not started |
| 7 | Loops | Doing something many times | Not started |
| 8 | Lists | Holding many values at once | Not started |
| 9 | Classes | Making my own kinds of thing | Not started |

---

# STAGE 2 — THE ENGINE
**7 Jan – 24 Feb 2027**

Now C# meets Unity. This stage moves faster, because I already understand scenes, GameObjects,
components and prefabs from using the editor.

| # | Topic | Status |
|---|---|---|
| 10 | Components — how a script attaches to an object | Not started |
| 11 | Frames and `Update` — code that runs all the time | Not started |
| 12 | Moving and rotating things | Not started |
| 13 | Input — keyboard and mouse | Not started |
| 14 | Collisions and triggers | Not started |
| 15 | Making and removing objects while the game runs | Not started |
| 16 | UI — text and buttons that react | Not started |

---

# STAGE 3 — SYSTEMS
**25 Feb – 24 Apr 2027**

| # | Topic | Status |
|---|---|---|
| 17 | Many scripts talking to each other, without a mess | Not started |
| 18 | Interfaces and events — keeping parts separate | Not started |
| 19 | ScriptableObjects — data kept apart from behaviour | Not started |
| 20 | Saving and loading | Not started |
| 21 | Custom Inspectors — building my own tools | Not started |
| 22 | Reading other people's code | Not started |
| 23 | Fixing my own early code | Not started |

---

# HOW SESSIONS WORK

| Word | Meaning |
|---|---|
| **Stage** | One of the three above. Takes weeks. |
| **Topic** | One numbered row. Takes 2–4 days. |
| **Session** | One sitting at the computer. One or two hours. |
| **Step** | One instruction. One line of code. A few minutes. |

**The loop, every step:**

1. Claude gives me one instruction.
2. I write one line of code.
3. I run it.
4. I say what I saw.
5. Claude checks it and gives the next instruction.

**One step = one instruction = one thing to report.** At most one block of code for me to type,
and Claude never asks for more than one answer in a single step. If a step ever breaks this, I say
**"split it"** and Claude splits it into separate steps.

**If I am stuck:** I say "stuck". I get a smaller hint. Not the answer. I never sit stuck for more
than two minutes.

**Claude will not write my code.** If Claude writes it, I learn nothing. This was already tested
and proved on 16 November 2026.

---

# WHAT GOES WHERE

## There are exactly two documents

| File | Who it is for | What it holds |
|---|---|---|
| `PLAN.md` | **Me** | Everything. Where I am, where I am going, dates, how we work. |
| `README.md` | **Visitors to GitHub** | Short and fixed in size. What the project is, the 23-topic status table, how the folders are organised. Factual only — nothing personal, no story. It points here for detail. |

No third document. No session notes, no reference sheets, no summaries, no cheat sheets. If Claude
wants to write a new document, Claude must ask first and give a reason. `README.md` was added on
12 December 2026 after I asked for it.

Everything else in the project is either my code or Unity's own files.

## The complete list of what will exist

| Path | What it is | How many by April 2027 |
|---|---|---|
| `PLAN.md` | This file | 1 |
| `README.md` | The GitHub front door | 1 |
| `.gitignore` | Tells git to skip Unity's generated files | 1 |
| `Assets/_Learning/01_Statements/` … `23_Refactoring/` | My code, one folder per topic | 23 folders |
| `Assets/Scenes/`, `Assets/Settings/` | Unity's files. Not mine. Do not touch. | unchanged |

So after three months I have two documents and 23 numbered folders of my own code. Folder 7 is
loops. Folder 18 is interfaces. That is an index, not a pile.

## GitHub

Repository: **https://github.com/sakib13/scratchbuilt** · public · created 12 December 2026.

My name is the only name on it. Nothing else is ever credited as an author or contributor.

**When I say "close out for today", Claude does all of this, in order, then confirms:**

| # | Action |
|---|---|
| 1 | Update `PLAN.md` — topic status, `Next step`, `Last updated` |
| 2 | Update the `README.md` status table if a topic finished |
| 3 | Commit the work with a plain message naming the topic |
| 4 | Push to GitHub |
| 5 | Report back what was pushed — only then is it safe to close the window |

Nothing is pushed in the middle of a session unless I ask.

## When Claude updates this file

Claude cannot tell when I stop for the day. I may just close the laptop. So updates are **not**
tied to a session ending. They are tied to my position changing:

| Trigger | What changes |
|---|---|
| **My position moves** — a step is finished, so the next step is different | The `Next step` line. The `Last updated` date. |
| **A topic is finished** | That topic's status cell: `← I am here` → `Done`. The next topic becomes `← I am here`. |

This means the file is correct at every moment. Whenever I close the chat — planned or not — the
`WHERE I AM NOW` block already says the truth.

Two extra cases:

- **I stop for a week or more.** Claude moves the dates and says by how much.
- **The plan itself is wrong.** Claude must tell me what and why, in chat, before changing it.

Claude states every change in one line in chat. Claude never edits this file silently, and never
edits a part that is not in the table above.

## What stays in chat and dies there

Instructions. Hints. My questions. Corrections to my code. Explanations of concepts.

None of it is written to a file. If I need a concept again, I ask again — asking twice is cheaper
than searching through notes, and the second answer will be better because Claude knows what I
got wrong the first time.

---

# WHAT I WANT FROM THIS

To sit down with my own idea, build it myself, and know it is mine. Not adapt someone else's code
and quietly know I could not have written it.

I am not trying to become a programmer. I am trying to stop being a designer who is blocked.

So these matter: building my own prototypes without waiting for a developer. Reading a codebase
well enough to argue with a developer as an equal. Making my own tools.

These do not matter: algorithms, optimisation theory, computer science. Not on my path.

**Target applications:** normal video games, and XR applications.

---

# NOT IN THIS PLAN

XR specifics, multiplayer, shaders, DOTS, performance tuning.

All of these come later, and much faster, once the language stops being the problem.
