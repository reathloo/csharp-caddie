# What is code golf?

Code golf is the practice of solving a defined programming challenge with the smallest submission accepted by that challenge’s rules. The language, compiler, runtime, input contract, output contract, and counting method are part of the problem.

C# is not designed as a golfing language. Its explicit types, statement punctuation, method names, and application structure create overhead compared with dedicated golfing languages. That overhead makes C# interesting to study: shortening a solution often requires a precise understanding of expressions, conversions, overload resolution, control flow, the standard library, and the exact input domain.

## More than removing whitespace

Source reduction happens at several levels:

1. **Lexical:** remove unnecessary whitespace, punctuation, and repeated names.
2. **Syntactic:** choose a shorter equivalent construct.
3. **Semantic:** exploit a type, operator, or library behavior.
4. **Representational:** encode data more compactly.
5. **Algorithmic:** replace the entire method with a shorter idea.

The largest gains often come from changing the representation or algorithm rather than polishing individual tokens.

## The challenge contract comes first

Before golfing, determine:

- what counts as a submission;
- how source length is measured;
- which inputs are guaranteed;
- the exact required output;
- which language and runtime version is used;
- which libraries and project settings are provided;
- whether failure, timing, randomness, or side effects are observable.

A shorter program that violates the contract is not a valid improvement.

