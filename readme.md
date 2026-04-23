# Agile Project Management Tool

A lightweight Scrum management system built with C# and .NET, designed to help small development teams manage their agile workflows efficiently.

## 🎯 Project Overview

This application provides a comprehensive digital solution for managing Scrum based software development projects. It implements a three-tier MVC architecture with a SQL database backend, enabling teams to track user stories, manage tasks, monitor sprint progress, and generate detailed project reports.

## ✨ Key Features

### Core Functionality
- **Multi Project Management**: Handle multiple projects simultaneously with easy switching between them
- **User Story Tracking**: Manage user stories through their complete lifecycle (Backlog → Sprint → Done)
- **Task Management**: Create, assign, and track individual tasks with detailed parameters
- **Team Collaboration**: Link team members to projects and assign them to specific tasks
- **Dependency Management**: Define and enforce dependencies between user stories and tasks
- **State Validation**: Automatic validation ensures tasks and stories can only transition when prerequisites are met

### Reporting & Analytics
- **Project Reports**: Overall project status with completion rates and user story breakdowns
- **Sprint Reports**: Current sprint progress with planned vs actual completion rates
- **User Story Reports**: Detailed story status with task lists and time tracking
- **Task Reports**: Complete task details including assignments, time estimates, and deadlines
- **Person Reports**: Individual workload overview across all assigned projects

### Advanced Features (Planned)
- Graphical User Interface (Windows Forms/WPF)
- Visual Burn Charts
- Role-Based Access Control (Admin, Product Owner, User)
- Sprint Feasibility Checks
- Team Capacity Planning
- Sprint Week Templates

## 🏗️ Architecture

The application follows a strict **three-tier MVC architecture**:
```
┌─────────────────────────────────────────┐
│         VIEW (User Interface)           │
│    Console UI / GUI (Windows Forms)     │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│       CONTROLLER (Business Logic)       │
│   Validation, Data Processing, Rules    │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│         MODEL (Data Layer)              │
│   Database Operations, SQL Queries      │
└─────────────────────────────────────────┘
```

**Design Principles:**
- Each layer is implemented as separate, independent modules
- Layers communicate only through well-defined interfaces
- Any layer can be replaced without affecting others
- Clear separation of concerns ensures maintainability

## 🗃️ Data Model

The system manages five main entities:

1. **Projects**: Container for user stories and team members
2. **User Stories**: Feature requirements with state tracking and dependencies
3. **Tasks**: Individual work items with time estimates, priorities, and assignments
4. **Teams**: Groups of people working on projects
5. **Persons**: Team members with roles and project associations

### State Management

**User Story States:**
- Project Backlog
- In Sprint
- Done

**Task States:**
- To Be Done
- In Process
- Done

States transition with automatic validation of dependencies and prerequisites.

## 🛠️ Technology Stack

- **Language**: C# (.NET Core / .NET Framework)
- **IDE**: Visual Studio
- **Database**: SQL Server (or any SQL database supported by .NET)
- **Architecture**: MVC (Model-View-Controller)
- **ORM**: Entity Framework Core (planned)

## 📋 Project Status

**Current Phase**: Initial Development

**Completed:**
- [x] Project planning and requirements analysis
- [x] ER model design
- [x] Database schema design
- [ ] UML class diagrams
- [ ] Core model layer implementation
- [ ] Controller layer implementation
- [ ] Console-based view layer
- [ ] Basic CRUD operations
- [ ] State transition logic
- [ ] Report generation

## 🚀 Getting Started

### Prerequisites
```bash
- .NET 6.0 SDK or later
- Visual Studio 2022 (or VS Code with C# extension)
- SQL Server (or LocalDB for development)
```

### Installation
```bash
# Clone the repository
git clone https://github.com/iamharryda/A-Awesome-Kanban-Tool

# Navigate to project directory
cd agile-project-management-tool

# Restore dependencies
dotnet restore

# Update database connection string in appsettings.json

# Run database migrations
dotnet ef database update

# Run the application
dotnet run
```

## 📁 Project Structure
```
AgileProjectManagementTool/
├── Model/                  # Data layer (database operations)
│   ├── Entities/          # Database entities
│   ├── Context/           # Database context
│   └── Repositories/      # Data access logic
├── Controller/            # Business logic layer
│   ├── Validators/        # Business rule validation
│   └── Services/          # Core business operations
├── View/                  # User interface layer
│   ├── Console/           # Console-based UI
│   └── GUI/               # Windows Forms (future)
├── Documentation/         # Technical documentation
│   ├── ER-Model.pdf
│   ├── UML-ClassDiagram.pdf
│   └── ProjectPlan.md
└── Tests/                 # Unit and integration tests
```

## 📊 Development Workflow

This project follows Scrum methodology with:
- Weekly sprint cycles
- Daily stand-ups (documented)
- Weekly backlog snapshots
- Sprint retrospectives
- Continuous integration

## 📝 Documentation

Comprehensive documentation includes:
- [Project Plan](./Documentation/ProjectPlan.md)
- [ER Model](./Documentation/ER-Model.pdf)
- [Database Design](./Documentation/DatabaseDesign.md)
- [UML Class Diagrams](./Documentation/UML-ClassDiagram.pdf)
- [API Documentation](./Documentation/API.md)
- [Test Plans & Reports](./Documentation/Testing/)

## 🧪 Testing

The project includes:
- Unit tests for business logic
- Integration tests for database operations
- Acceptance tests for key features
- Detailed test reports for critical functionality

Run tests:
```bash
dotnet test
```

## 👥 Team

**Developer**: Sayeed Anwar  
**Institution**: LAB university of Applied Sciences 
**Course**: Agile Application Development Project
**Semester**: Spring 2025

## 📈 Sprint Tracking

Weekly backlog snapshots and activity logs are maintained in:
- [Sprint Backlogs](./Documentation/Sprints/)
- [Activity Diary](./Documentation/ActivityDiary.md)
- [AI Usage Report](./Documentation/AI-Usage.md)

## 🤝 Contributing

This is an academic project. Feedback and suggestions are welcome through issues and pull requests.

## 📄 License

This project is developed as part of academic coursework at Business College Helsinki.

## 🙏 Acknowledgments

- Course instructors for project guidance
- Scrum methodology framework
- .NET and Entity Framework documentation

---

**Note**: This is an active learning project. Features and documentation are continuously evolving as the project progresses through development sprints.

**Last Updated**: January 2025
