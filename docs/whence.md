# Why "Quiddity"?

*A short note on the name of this Inform 7 compiler port.*

---

The name carries two meanings, one from medieval philosophy and one from modern fiction. Both describe what this project is for.

## 1. The Philosophical Meaning: Guarding the "Whatness"

**Quiddity** comes from the Latin *quidditas*, built from *quid*, meaning "what." Literally, it means *whatness*: the essence of a thing, the answer to the question *"What is it?"*

Scholastic philosophers, Thomas Aquinas among them (notably in *De Ente et Essentia*), used the term for what a thing fundamentally is, as opposed to the incidental features it happens to have.

That distinction is the whole design of this project. (See [*Received According to the Receiver*](meditation.md) for the longer version.) Quiddity is the Inform 7 compiler carried from one body into another: from literate C, built with inweb, into C# on .NET. A compiler, like anything else, has:

- **Substance:** what it does to a story. The source text it accepts, the meaning it assigns, the Inter and Inform 6 it generates, the problems it reports. This is the compiler's quiddity, and it must survive the port exactly.
- **Accidents:** how it happens to be built. The implementation language, the memory allocator, the global variables, the build tooling. These are exactly what the port is allowed to change.

So the name isn't a claim that Quiddity *is* Inform 7. It's a statement of purpose:

> **The port exists to preserve the quiddity of the compiler it carries.**

Whatever language, runtime, or architecture the compiler ends up in, what it *is* should arrive intact. When there's a choice between a cleaner design and identical output, identical output comes first.

## 2. The Literary Meaning: The Sea of Other Worlds

In Clive Barker's *Books of the Art* (*The Great and Secret Show* and *Everville*), **Quiddity** is a dream-sea lying beneath ordinary reality. Most people touch it only a handful of times in their lives. The Art is the rare power to reach it at will.

Inform 7 source text is a lot like that. A story written in plain English sentences ("The Counting House is a room.") is a world described but not yet made. The compiler is what turns that description into something a machine can run: it opens the door, and the world takes shape.

Two more places from the same books name the project's other parts:

| Name | In Barker | In Quiddity |
|---|---|---|
| **Ephemeris** | An island in Quiddity, where dreamers land and glimpse the Great and Secret Show itself | The interpreter, where a story is played |
| **Cosm** | The physical, waking universe that people live in | The IDE, where an author sits down and works |

## Two Readings, One Job

| Reading | What "Quiddity" means | What the project does |
|---|---|---|
| Scholastic | The essence of a thing | Preserves the compiler's behavior exactly through the port |
| Barkerian | A sea of other worlds | Turns written worlds into playable ones |

One meaning is about **fidelity** and the other is about **wonder**. A good compiler port needs both: it should be exact enough to stay what it was, and open enough (re-entrant, embeddable, ready for editors and new tools) to let more people reach the worlds it makes.
