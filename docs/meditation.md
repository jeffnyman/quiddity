# Received According to the Receiver

*A small meditation on a scholastic axiom and what it can teach someone porting a compiler.*

---

## The Axiom

> **Quidquid recipitur ad modum recipientis recipitur.**\
> *Whatever is received is received according to the mode of the receiver.*

This is an old principle from medieval scholastic philosophy. Thomas Aquinas uses it in several places, including the *Summa Theologiae* (I, q. 75, a. 5). The idea is simple once you hear it:

- Water poured into a square jar takes a square shape. Poured into a round jar, it takes a round one. The water is the same; the jar decides the shape.
- A sermon heard by a child and a sermon heard by a theologian are the same words, but they are not received the same way.
- Sunlight through stained glass comes out colored. The light didn't change its nature, but the glass gave it a particular manifestation.

The thing received is real and has its own nature. But *how* it shows up is bounded, shaped, and sometimes limited by whatever receives it.

This turns out to be an unusually good lens for thinking about porting a compiler.

---

## The Setup: A Compiler Changing Vessels

Inform 7 is a compiler for interactive fiction. An author writes a story in English sentences; the compiler reads them, builds a model of the world they describe, and produces code a virtual machine can run.

Inform 7 is also a literate program. Its source is a collection of `.w` "webs," prose and code interleaved, which a tool called inweb "tangles" into C. That C is compiled into the `inform7` binary.

Quiddity takes that compiler and pours it into a new vessel: C#, on .NET, with its own memory model, type system, and idioms.

| Role | In the axiom | In this project |
|---|---|---|
| What is received | The form | The Inform 7 compiler's behavior |
| The receiver | The vessel | The implementation (C, then C#) |
| The mode | How the vessel can hold things | Language, runtime, architecture |

The same compiler, received by C and by C#, will be *one compiler* manifesting in *two modes*.

---

## Inform Already Knows This

The axiom isn't something we're forcing onto Inform. Its own architecture was built around it.

### Inter: one form, many receivers

Since Inform 10, the compiler does not write its final output directly. It produces **Inter**, an intermediate representation, and then hands that Inter to code generators in the `final` module. One generator emits Inform 6 source; another emits C.

The story is compiled once. How it is finally expressed depends on which generator receives it. That's the axiom turned into a pipeline.

### Kits and languages: the receiver declares its mode

The Standard Rules, the kits, and even the English language support are not hard-wired into the compiler. They are supplied as resources and loaded at run time. Replace English Language with another language extension and the same compiler receives source text in a different mode.

Inform was designed from the start around the expectation that the same core would be received by different hosts, targets, and languages.

---

## Substance and Accidents

Here's where the scholastic toolkit earns its keep. The axiom says the receiver shapes what is received. But it does **not** say the receiver gets to change *everything*.

Thomist philosophy distinguishes between:

- **Substance**: what a thing fundamentally *is*.
- **Accidents**: properties a thing *has* that could vary without it becoming something else (color, size, position).

A port can draw exactly this line.

### Substance: must be received identically

These belong to the compiler itself. The port must agree with the original on them exactly:

- which source texts are accepted, and what they mean
- the world model built from the assertions
- the Inter generated, symbol for symbol
- the Inform 6 and C produced from that Inter
- the problem messages reported for faulty source, word for word
- the order in which everything above appears

If the port and the original disagree here, the port has no legitimate "mode" to appeal to. **The port is simply wrong.**

### Accidents: may vary by receiver

These belong to the implementation. They are what the port exists to change:

- the implementation language
- arena allocation versus garbage collection
- hundreds of global variables versus a single `CompilationContext`
- hand-rolled linked lists and string buffers versus standard collections
- the literate build toolchain versus an ordinary solution file

A good port **preserves the substance exactly while letting the accidents vary**.

> *A curious aside for the theologically inclined:* this is the reverse of Aquinas's account of the Eucharist, in which the accidents remain while the substance changes. In a port, the dangerous bug is a version of that: code that reads like a faithful translation, line for line, while quietly producing different output. That is exactly the kind of failure you most need to catch.

---

## The Axiom Runs Backward Through History

Receivers don't only receive. Over time, they shape the forms themselves.

Inform 7 was written in C, and C left fingerprints on its behavior. Objects are walked in the order they were allocated. Allocation counters end up in the names of generated symbols. Hash functions decide the order in which some tables are visited. A sort with ties resolves them however the C library happens to.

None of these were meant to be part of what the compiler *is*. They were features of the old vessel. But they reach the output, and so they have become part of the substance. The mode of the past receiver became part of the form.

The result is a strange inheritance: a port has to deliberately reproduce some of C's habits in order to receive the compiler faithfully. Only once parity is proven can those habits be examined, one by one, and either kept as substance or released as accident.

---

## What This Means When You Port One

If you're carrying a compiler from one language into another, the axiom suggests a few principles.

### 1. Describe yourself honestly

Quiddity is not `inform7`, and it doesn't call itself that. It names its source, keeps the original copyrights, records the upstream commit it follows, and documents how it differs. A port that claims to be the original invites people to rely on a mode it doesn't possess.

### 2. Test along the substance/accident line

When you write tests:

- **Assert on substance:** the generated Inter, the generated Inform 6 and C, the problem messages, compared byte for byte against the original compiler.
- **Don't assert on accidents:** internal data structures, class shapes, how state happens to be organized.

This way, a refactor of the implementation can't masquerade as a regression, and a regression can't hide behind "well, it's just built differently now."

### 3. Architect along the same line

Structure the port the way the axiom structures reality:

```
┌──────────────────────────────────────┐
│  Source text     (what is received)  │
└──────────────────┬───────────────────┘
                   │
┌──────────────────▼───────────────────┐
│  Compiler core    (substance)        │
│  faithful, deterministic, identical  │
│  in output to the original           │
└──────────────────┬───────────────────┘
                   │
┌──────────────────▼───────────────────┐
│  Hosts            (accidents)        │
│  CLI │ language server │ embedding   │
└──────────────────────────────────────┘
```

Inter already models this split for code generation. The `CompilationContext` imposes the same discipline on the compiler's own state. Then adding a new host changes only the **mode of reception**, never **what is received**.

---

## A Closing Thought

Philosophical axioms can feel distant from code. But good design principles often turn out to be very old ideas wearing new clothes. A medieval friar thinking about how the intellect receives knowledge and a programmer thinking about how C# receives a compiler written in C are, in a real sense, asking the same question:

> *What belongs to the thing itself, and what belongs to the one receiving it?*

Get that distinction right and a port becomes clearer to build, easier to test, and more faithful to the compiler it exists to carry.
