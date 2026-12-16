## Tech Debt: The Query Mutilator

Tech Debt: The Query Mutilator is an educational tool designed to demonstrate how quickly software becomes difficult to understand when readability and maintainability are treated as optional.

The project takes readable SQL and transforms it into increasingly hostile, difficult-to-maintain variants while preserving behavior. Queries continue to produce the same results and are intended to retain equivalent semantics, but become progressively more difficult for humans to understand, review, troubleshoot, and modify.

The goal is not to generate incorrect code.

The goal is to demonstrate why coding practices such as meaningful structure, formatting, naming, consistency, and simplicity matter.

## Examples

A readable query:

SELECT
    CustomerId,
    CustomerName
FROM dbo.Customers
WHERE IsActive = 1;

may be transformed through techniques such as:

* Removal of helpful formatting and indentation
* Insertion of distracting or excessive whitespace
* Introduction of misleading visual structure
* Encoding and runtime reconstruction of SQL text
* Addition of semantically equivalent noise
* Expansion of otherwise simple constructs into more complex forms

All transformations are intended to preserve behavior while increasing the difficulty of understanding the query.

## Why?

Most code quality discussions focus on best practices.

This project approaches the problem from the opposite direction:

> What happens if we deliberately ignore those practices?

The Query Mutilator explores the limits of code transformation and readability while demonstrating the practical value of maintainability.

As development progressed, the project evolved into something larger than the original joke.

To support deterministic transformations, reproducibility, and automated testing, a reusable framework emerged containing:

* Deterministic random generation
* Code transformation primitives
* Language-aware formatting utilities
* Tokenization and lexical analysis
* Synthetic text generation
* Testability-focused design

## Reproducible Randomness

Every transformation can be reproduced using a seed.

This allows generated output to be:

* Replayed
* Debugged
* Unit tested
* Shared with others

The framework distinguishes between explicitly supplied seeds and automatically generated seeds while preserving reproducibility of all generated results.

## Testing

Testing is a major focus of the project.

Several categories of tests are maintained:

### Functional Tests

Verify that public contracts behave correctly.

Examples include:

* Deterministic generation
* Character selection
* Date generation
* Tokenization behavior
* SQL transformation behavior

### Statistical Tests

Validate assumptions about probabilistic behavior.

Examples include:

* Boolean distributions
* Random selection patterns
* Probability-based generation

### Assumption Tests

Document framework and runtime assumptions relied upon by the implementation.

These tests exist to validate behavior that may otherwise be treated as undocumented knowledge.

Additional details can be found in:

* docs/bugs-found-by-tests.md
* docs/project-structure.md

## Beyond SQL

Although Query Mutilator began as a T-SQL experiment, many of the underlying problems are shared with synthetic data generation.

Generating realistic filenames, paths, identifiers, names, dates, and other structured data requires many of the same techniques used when generating believable noise inside transformed queries.

Because of this, the framework has been designed with reuse in mind.

Future projects may build on the same generation framework to create test data, CSV files, XML documents, JSON payloads, and other realistic synthetic datasets.

## Status

This project is under active development and currently serves as both:

* An educational demonstration of technical debt and maintainability.
* A reusable framework for deterministic generation and code transformation.