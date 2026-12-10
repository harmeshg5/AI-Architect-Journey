# AI Architect Journey

A 150-day hands-on learning workspace for building AI and ML applications with Python, C#, ASP.NET Core, Azure, AWS, and enterprise architecture patterns.

For a portable learning checkpoint and instructions for continuing with another AI tool, see [LEARNING-CONTEXT.md](LEARNING-CONTEXT.md). For beginner-friendly setup and run instructions, see [USER-GUIDE.md](USER-GUIDE.md).

## Current Progress

| Area | Status | Evidence |
|---|---|---|
| Day 1 - AI Fundamentals | Completed | Concepts reviewed and practical terminology understood |
| Day 2 - Machine Learning Fundamentals | Completed | [Customer classifier](AI-Python-Lab/Day02_MachineLearning/customer_classifier.py); training data and six unseen-message predictions verified |
| Day 3 - Python Essentials for AI and Data Handling | Planned | NumPy, Pandas, arrays, DataFrames, data cleaning, and basic analysis |
| Python Lab | Ready | Virtual environment and learning exercises |
| C# Classification Lab | Ready | [Rule-based classification sample](AIArchitectJourney/Day01Classification/Program.cs) |
| ASP.NET Core API | Ready | [Starter Web API](Day01Api/Program.cs) |

The Python classifier now has 36 training messages: 9 examples for each of Account Access, Payment, Delivery, and Refund. Its latest test run reported 66.67% accuracy on the small test split; see [LEARNING-CONTEXT.md](LEARNING-CONTEXT.md) for the current exercise checkpoint.

## Workspace Structure

```text
AI Journey/
├── AI-Python-Lab/
│   └── Day02_MachineLearning/
├── AIArchitectJourney/
│   └── Day01Classification/
├── Day01Api/
├── 00-learning-notes/         # Future daily notes
├── 01-ai-fundamentals/        # Future AI theory and exercises
├── 02-python-for-ai/          # Future Python and data exercises
├── 03-llm-engineering/        # Future prompts and language models
├── 04-dotnet-ai/              # Future C# and .NET AI integration
├── 05-vector-databases/       # Future embeddings and vector search
├── 06-rag/                    # Future retrieval applications
├── 07-ai-agents/              # Future tools and workflows
├── 08-azure-ai/               # Future Azure services
├── 09-aws-ai/                 # Future AWS services
├── 10-production-ai/          # Future deployment and monitoring
├── 11-architecture/           # Future architecture decisions
├── projects/
│   ├── project-01-ai-chat/
│   ├── project-02-enterprise-rag/
│   ├── project-03-business-agent/
│   ├── project-04-enterprise-knowledge-assistant/
│   └── project-05-aws-genai/
├── README.md
├── USER-GUIDE.md
├── LEARNING-CONTEXT.md
├── Projects.txt
├── Repository Structure.txt
└── All Usefull Commands.txt
```

Directories listed for future phases are created as work begins.

## Learning Roadmap

1. AI and machine learning fundamentals
2. Python for AI and data science
3. Large language model engineering
4. .NET AI application development
5. Embeddings and vector databases
6. Retrieval-Augmented Generation (RAG)
7. AI agents and tool calling
8. Azure AI
9. AWS AI
10. Production operations
11. Enterprise architecture

## Portfolio Projects

| Project | Planned Days | Technology Focus |
|---|---|---|
| AI Chat Application | 35-42 | ASP.NET Core, C#, streaming, React or Angular |
| Enterprise RAG | 85-95 | Documents, embeddings, retrieval, citations |
| Business AI Agent | 105-112 | APIs, SQL, tools, approvals, logging |
| Enterprise Knowledge Assistant | 113-145 | RAG, Azure AI, RBAC, Docker, monitoring |
| AWS GenAI Application | 126-135 | Bedrock, S3, IAM, Lambda |

## Run the Current Examples

Run the C# rule-based example:

```powershell
dotnet run --project .\AIArchitectJourney\Day01Classification\Day01Classification.csproj
```

Run the Python machine-learning example:

```powershell
.\AI-Python-Lab\.venv\Scripts\python.exe .\AI-Python-Lab\Day02_MachineLearning\customer_classifier.py
```

Run the starter API:

```powershell
dotnet run --project .\Day01Api\Day01Api.csproj
```

For simple, step-by-step instructions, see [USER-GUIDE.md](USER-GUIDE.md).

## Documentation Updates

This repository will be updated after each learning day with:

- Completed day and topic
- Added exercises and source files
- Commands and test results
- Lessons learned and remaining questions
- README and user-guide progress updates

## Safety and Secrets

Never commit API keys, passwords, certificates, Azure or AWS credentials, or private customer data. Add environment-specific secrets to ignored local files and use environment variables or a secrets manager in deployed applications.
