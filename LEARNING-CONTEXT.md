# AI Architect Journey - Learning Context and Handoff

Use this document to continue the learning journey after a break or with a different AI tool. Treat it as the portable source of truth for goals, learning approach, progress, and the next step. Update it when the project progresses.

## Learner Goal

Become capable of designing and building practical AI and machine-learning applications, with a focus on enterprise solutions using Python, C#, ASP.NET Core, Azure, and AWS.

The journey is planned for 150 days and approximately 600 learning hours. The goal is understanding and building—not just completing tutorials—including the ability to explain design choices, evaluate results, and apply responsible engineering practices.

## Learning Strategy

- Learn one day's concepts at a time, then apply them in a practical exercise.
- Explain new ideas in plain language and connect them to real business use cases.
- Use Python for data and machine-learning foundations; use C#/.NET for enterprise application development.
- Build from small experiments toward complete portfolio projects.
- Prefer hands-on examples, readable code, and focused changes over unnecessary complexity.
- Verify code by running the smallest relevant command and report the actual result.
- Explain important errors and trade-offs; do not silently make assumptions about learning goals.
- Keep examples safe: do not put credentials, secrets, or private customer data in source control.

## Progress Snapshot

### Day 1 - AI Fundamentals

**Status: Completed**

Topics covered:

- Define Artificial Intelligence in your own words.
- Differentiate AI, Machine Learning, Deep Learning, and Generative AI.
- Compare traditional software with AI-powered software.
- Recognize major AI categories and enterprise use cases.
- Understand the learning roadmap.
- Explain why .NET developers are well positioned to build AI applications.

### Day 2 - Machine Learning Fundamentals

**Status: Completed**

Topics being studied:

- Machine learning in practical terms and how a model learns
- Features, labels, datasets, and predictions
- Training, validation, and test datasets
- Prediction, classification, and regression
- Accuracy and why it can be misleading
- The enterprise machine-learning workflow
- Differences between an ML model and a conventional C# service

**Current exercise checkpoint: Exercises 1 and 2 are complete.**

The Python customer-message classifier has 36 examples, with 9 examples in each category: Account Access, Payment, Delivery, and Refund. Twelve varied examples were added for Exercise 1 (three per category). The most recent run completed successfully and reported **66.67% accuracy** on its test split. Treat this as the result of that particular run and small dataset, not a general guarantee of model quality.

For Exercise 2, the classifier was run against six unseen messages. It predicted Account Access for both sign-in/profile messages, Payment for the bank-rejected payment and duplicate billing messages, Delivery for the courier message, and Refund for the returned-money message. All six predictions matched their intended categories.

Relevant files:

- [Python customer classifier](AI-Python-Lab/Day02_MachineLearning/customer_classifier.py)
- [C# rule-based classifier](AIArchitectJourney/Day01Classification/Program.cs)
- [ASP.NET Core starter API](Day01Api/Program.cs)

### Day 3 - Python Essentials for AI and Data Handling

**Status: Planned - learner expects to start next**

Planned topics:

- NumPy and arrays
- Pandas and DataFrames
- Data cleaning
- Basic data analysis

The purpose is to build Python foundations for later machine learning, deep learning, and generative AI work. Do not mark Day 3 started or completed until the learner begins and confirms progress.

**Next step:** Start Day 3 with the learner. Explain concepts in sequence and provide practical exercises using NumPy and Pandas.

## Roadmap

The planned learning phases are:

1. AI Fundamentals
2. Python for AI
3. LLM Engineering
4. .NET AI
5. Vector Databases
6. RAG
7. AI Agents
8. Azure AI
9. AWS AI
10. Production AI
11. Architecture

Planned portfolio targets:

| Project | Target days | Intended outcome |
|---|---:|---|
| AI Chat Application | 35-42 | AI API with streaming and a web client |
| Enterprise RAG / Document Intelligence | 85-95 | Document ingestion, retrieval, and citations |
| Business AI Agent | 105-112 | Tool execution, workflows, and approvals |
| Enterprise Knowledge Assistant | 113-145, alongside cloud learning | Enterprise assistant with RAG, access control, and operations |
| AWS GenAI Application | 126-135 | GenAI application using AWS services |

These are roadmap targets, not claims that the projects or phases are already implemented. Adjust dates or scope only with the learner's direction.

## Current Workspace

- `AI-Python-Lab/`: Python learning experiments; currently contains the Day 2 classifier.
- `AIArchitectJourney/`: C# learning applications; currently contains a rule-based classifier.
- `Day01Api/`: starter ASP.NET Core API.
- `Projects.txt`: portfolio project and certification planning.
- `Repository Structure.txt`: intended high-level folder layout.
- `All Usefull Commands.txt`: useful setup and development commands.
- `README.md`: concise technical overview and run commands.
- `USER-GUIDE.md`: beginner-friendly explanations and usage instructions.

Some folders in the roadmap are planned and may not exist yet. Check the actual workspace before claiming a feature or folder is implemented.

## How to Continue in a New Session

1. Provide this document and, when possible, the project folder or relevant source files to the AI tool.
2. Tell it the current day, topic, and exercise—or ask for the next task if you want one.
3. Ask it to first restate the current checkpoint and proposed next step.
4. Work on one exercise or focused task at a time.
5. Run and verify the result.
6. Update this document, `README.md`, and `USER-GUIDE.md` to reflect confirmed progress.

Suggested prompt:

> Read `LEARNING-CONTEXT.md`, `README.md`, and `USER-GUIDE.md` first. Continue my AI Architect Journey using the goals, teaching style, roadmap, and current checkpoint in the handoff document. I am currently on Day [number], working on [topic/exercise]. First summarize where I left off, then help me with this task. Explain concepts clearly, make only the changes needed, run an appropriate verification, and update the progress documentation based only on what we completed and verified.

## Documentation Update Rules

After each learning session:

- Update the Day status and checkpoint here; distinguish completed, in-progress, and planned work.
- Record relevant files, outcomes, and verified test or run results.
- Keep [README.md](README.md) concise and update its progress summary and links.
- Update [USER-GUIDE.md](USER-GUIDE.md) when a beginner-facing command, explanation, or troubleshooting step changes.
- Keep roadmap targets and project descriptions consistent with [Projects.txt](Projects.txt).
- Never record a result as verified if it was not run, and do not claim the learner understands a concept solely because code was generated.
- Keep secrets, credentials, and private information out of all project documentation.
