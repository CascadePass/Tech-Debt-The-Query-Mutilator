# Project Structure

## Overview

Tech Debt: The Query Mutilator began as a humorous experiment intended to demonstrate how difficult code can become when maintainability is ignored.

As development continued, the project evolved into a reusable framework for deterministic generation, text manipulation, testing, and code transformation.

The solution is intentionally split into several projects to demonstrate separation of concerns and testability.

## Projects

### QueryMutilator.App

The WPF user interface.

This project is responsible for:

- Input and output of source code
- User configuration
- Running transformation pipelines
- Displaying generated output

No transformation logic should live here.

### QueryMutilator.Core

The core library.

This project contains:

- RandomProvider
- TextGenerator
- TSqlTextGenerator
- CodeMutilator
- TSqlMutilator
- Tokenizers
- Configuration objects

The goal is for the core library to be reusable independently of the WPF application.

### QueryMutilator.Tests

Functional and correctness tests.

Examples include:

- Deterministic generation
- Constructor validation
- Tokenization behavior
- Random value generation
- String generation

These tests validate the public contracts of the library.

### Statistical.Tests

Statistical validation of probabilistic behavior.

Examples include:

- Random distribution checks
- Probability validation
- Randomness assumptions

These tests are not intended to guarantee correctness but to help identify unexpected distribution changes.

### Assumption.Tests

Tests documenting runtime and framework assumptions.

Examples include:

- Whitespace behavior
- Path handling
- Random number behavior
- Framework implementation details

These tests exist because the project occasionally relies on specific .NET behaviors.

## Architecture

The architecture intentionally separates responsibilities.

RandomProvider
    -> randomness

TextGenerator
    -> general text generation

TSqlTextGenerator
    -> SQL-specific text generation

CodeMutilator
    -> transformation pipeline

TSqlMutilator
    -> T-SQL-specific transformations

The goal is to enable reuse, deterministic execution, and unit testing.