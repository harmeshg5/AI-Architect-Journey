# AI Architect Journey - User Guide

This guide explains the project without assuming technical experience.

To continue after a break or with a different AI assistant, start with [LEARNING-CONTEXT.md](LEARNING-CONTEXT.md). It records the learning goal, strategy, roadmap, current checkpoint, and a reusable prompt.

## What Are We Building?

This workspace is a personal learning program for creating practical AI applications. It combines:

- **Python:** Data analysis and machine learning experiments
- **C# and ASP.NET Core:** Enterprise application development
- **Azure and AWS:** Cloud services for AI applications
- **RAG:** Giving AI answers from an organization's documents
- **AI agents:** Applications that use tools to complete tasks
- **Engineering practices:** Testing, security, Docker, monitoring, and architecture

## Where to Start

1. Open the [repository README](README.md) for the technical overview.
2. Open [Projects.txt](Projects.txt) to view projects and the certification plan.
3. Open [Repository Structure.txt](Repository%20Structure.txt) to see the intended folder layout.
4. Open [All Usefull Commands.txt](All%20Usefull%20Commands.txt) for useful Python, .NET, Docker, and Git commands.

## Completed Work

### Day 1: AI Fundamentals

The goal was to understand the difference between traditional programming and AI, and to recognize basic AI categories and use cases.

### Day 2: Machine Learning Fundamentals

**Status: Completed.**

The project now includes a customer-message classifier.

It learns examples for four types of requests:

- Account Access
- Payment
- Delivery
- Refund

The program:

1. Converts customer messages into numbers.
2. Splits examples into training and test groups.
3. Trains a machine-learning model.
4. Tests the model on unseen examples.
5. Predicts the category of new messages.

It contains 36 training examples and its latest run reported 66.67% accuracy on a small test split. A separate set of six unseen messages was also tested, and all six were assigned to their intended categories in the latest run.

Accuracy means that 66.67% of the test messages were classified correctly in the latest run. It is useful, but it does not tell the whole story, so later exercises will also examine category-level precision, recall, and data quality.

## Next Lesson: Day 3

**Status: Planned - not started yet.**

The next topic is Python essentials for AI and data handling:

- NumPy arrays
- Pandas DataFrames
- Data cleaning
- Basic data analysis

These skills prepare for more advanced machine learning, deep learning, and generative AI work.

## Main Folders

| Folder | Purpose |
|---|---|
| `AI-Python-Lab` | Python and machine-learning experiments |
| `AIArchitectJourney` | C# and .NET learning applications |
| `Day01Api` | ASP.NET Core Web API |
| `projects` | Complete portfolio applications created later |
| `01-ai-fundamentals` through `11-architecture` | Planned daily learning areas |

## Run the C# Rule-Based Example

This first C# example does not use machine learning. It checks for words such as "password," "payment," and "refund."

In PowerShell, run:

```powershell
dotnet run --project ".\AIArchitectJourney\Day01Classification\Day01Classification.csproj"
```

Enter a customer message when prompted.

## Run the Python Machine-Learning Example

The virtual environment in `AI-Python-Lab\.venv` already contains the required Python packages.

In PowerShell, run:

```powershell
".\AI-Python-Lab\.venv\Scripts\python.exe" ".\AI-Python-Lab\Day02_MachineLearning\customer_classifier.py"
```

The output shows the training data, category counts, model accuracy, detailed category results, and predictions for six new messages.

## Run the Starter Web API

In PowerShell, run:

```powershell
dotnet run --project ".\Day01Api\Day01Api.csproj"
```

Then open the local URL printed in the terminal. Use the `/weatherforecast` endpoint from a browser or API tool.

## Common Problems

### The virtual environment command does not work

Make sure PowerShell is open in the `AI Journey` folder. It can be opened using:

```powershell
cd "F:\AI Journey"
```

### Python is not recognized

Use the virtual environment's Python path shown above instead of the system `python` command.

### dotnet is not recognized

Install the .NET SDK and open a new PowerShell terminal. Verify it with:

```powershell
dotnet --info
```

### The model gives low or surprising accuracy

This can happen when:

- Training examples are too few
- Similar words appear in several categories
- The test set does not represent real customer messages
- The data split happens differently
- Some categories have much less data than others

Do not judge an AI system only by one accuracy number.

### A secret was accidentally created

Stop and remove the secret from source code immediately. Rotate or regenerate the credential, then move it to environment variables or a secrets manager.

## Daily Working Routine

For each day:

1. Tell Copilot the day and topic.
2. Read the topics in the guide.
3. Complete the practical exercise.
4. Run and verify the example.
5. Ask Copilot to explain mistakes or improve the solution.
6. Add learning notes and update progress.

## Important Terms

- **AI:** Software that performs tasks associated with human intelligence.
- **Machine Learning:** A method that learns patterns from examples instead of following only manually written rules.
- **Feature:** An input used for prediction, such as the words in a message.
- **Label:** The answer we want the model to learn, such as "Refund."
- **Training data:** Examples used to teach the model.
- **Test data:** Unseen examples used to measure performance.
- **Validation data:** Data used while tuning a model.
- **Classification:** Choosing a category.
- **Regression:** Predicting a numerical value.
- **RAG:** Retrieving relevant documents and using them to answer questions.
- **AI agent:** An application that can use tools and take steps to complete a task.
