# TechCorp Project Manager

A comprehensive enterprise project management application built with Angular and .NET, featuring Azure AD authentication and advanced role-based access control (RBAC).

## 🚀 Features

### **Core Functionality**
- **Project Management**: Create, manage, and track projects with team collaboration
- **Task Management**: Assign tasks, set priorities, track progress with real-time updates
- **Team Management**: Organize teams, manage roles, and control permissions
- **Dashboard Analytics**: Role-specific dashboards with key metrics and insights
- **Document Management**: Upload, organize, and share project documents
- **Real-time Collaboration**: Live updates, notifications, and team communication

### **Security & Authentication**
- **Azure AD Integration**: Enterprise-grade authentication with Microsoft accounts
- **Advanced RBAC**: 5-tier role system with granular permissions
- **JWT Authentication**: Secure API access with token-based auth
- **Audit Trail**: Complete system activity logging and compliance tracking

### **Enterprise Features**
- **Multi-tenant Architecture**: Support for multiple organizations
- **Advanced Reporting**: Customizable reports based on user permissions
- **API Documentation**: Comprehensive Swagger/OpenAPI documentation
- **Real-time Notifications**: SignalR-powered live updates
- **Mobile Responsive**: Full mobile and tablet support

## 🏗️ Architecture

### **Technology Stack**
- **Frontend**: Angular 17+ with Angular Material UI
- **Backend**: .NET 8 Web API with Entity Framework Core
- **Database**: Azure SQL Database
- **Authentication**: Azure AD with MSAL
- **Real-time**: SignalR for live updates
- **Infrastructure**: Azure App Service + Azure SQL
- **DevOps**: Azure DevOps with CI/CD pipelines

### **Project Structure**
```
techcorp-project-manager/
├── src/
│   ├── frontend/           # Angular 17+ application
│   │   ├── src/app/
│   │   │   ├── core/       # Authentication, guards, interceptors
│   │   │   ├── features/   # Feature modules (dashboard, projects, tasks)
│   │   │   ├── shared/     # Shared components and services
│   │   │   └── layout/     # Application layout components
│   │   └── environments/   # Environment configurations
│   ├── backend/            # .NET 8 Web API
│   │   ├── API/           # Controllers and API layer
│   │   ├── Application/   # Business logic and services
│   │   ├── Domain/        # Domain models and interfaces
│   │   ├── Infrastructure/ # Data access and external services
│   │   └── Tests/         # Unit and integration tests
│   └── shared/            # Shared models and contracts
├── infra/                 # Azure infrastructure (Bicep templates)
├── docs/                  # Comprehensive documentation
├── scripts/              # Build and deployment scripts
└── .github/workflows/    # CI/CD pipeline definitions
```

## 🛡️ Role-Based Access Control (RBAC)

### **Role Hierarchy**

| Role | Users | Projects | Tasks | Teams | Reports | System |
|------|-------|----------|--------|--------|---------|--------|
| **Super Admin** | Full CRUD | Full CRUD | Full CRUD | Full CRUD | All Reports | System Config |
| **Project Manager** | Read Team | CRUD Own Projects | CRUD Project Tasks | Update Project Teams | Project/Team Reports | - |
| **Team Lead** | Read Team | Read Assigned | CRUD Team Tasks | Read Own Team | Team Reports | - |
| **Developer** | - | Read Assigned | Update Own Tasks | - | Personal Reports | - |
| **Client/Viewer** | - | Read Assigned | Read Only | - | View Reports | - |

### **Permission System**
- `users.create`, `users.read`, `users.update`, `users.delete`
- `projects.create`, `projects.read`, `projects.update`, `projects.delete`
- `tasks.create`, `tasks.read`, `tasks.update`, `tasks.delete`, `tasks.assign`
- `teams.create`, `teams.read`, `teams.update`, `teams.delete`
- `reports.all`, `reports.project`, `reports.team`, `reports.personal`
- `audit.read`, `system.configure`

## ⚡ Quick Start

### **Prerequisites**
- Node.js 18+ and npm
- .NET 8 SDK
- SQL Server or Azure SQL Database
- Azure AD tenant with app registration

### **Installation**

1. **Clone and Setup**
```bash
git clone <repository-url>
cd techcorp-project-manager
```

2. **Backend Setup**
```bash
cd src/backend
dotnet restore
dotnet ef database update
dotnet run
```

3. **Frontend Setup**
```bash
cd src/frontend
npm install
ng serve
```

4. **Azure Configuration**
```bash
# Update appsettings.json and environment.ts with your Azure AD credentials
# Configure database connection string
# Set up SignalR hub URLs
```

### **Environment Variables**
```
# Azure AD Configuration
AZURE_CLIENT_ID=your-client-id
AZURE_CLIENT_SECRET=your-client-secret
AZURE_TENANT_ID=your-tenant-id

# Database
CONNECTION_STRING=your-sql-connection-string

# API Configuration
JWT_SECRET=your-jwt-secret
API_BASE_URL=https://localhost:7000
```

## 📚 Documentation

- [Setup Guide](./docs/SETUP.md) - Detailed installation and configuration
- [API Documentation](./docs/API.md) - Complete API reference
- [User Guide](./docs/USER_GUIDE.md) - End-user documentation
- [Developer Guide](./docs/DEVELOPER.md) - Development guidelines
- [Deployment Guide](./docs/DEPLOYMENT.md) - Azure deployment instructions

## 🔧 Development

### **Running Locally**
```bash
# Start backend (API will run on https://localhost:7000)
cd src/backend && dotnet run

# Start frontend (Angular will run on http://localhost:4200)
cd src/frontend && ng serve

# Database migrations
cd src/backend && dotnet ef migrations add "MigrationName"
cd src/backend && dotnet ef database update
```

### **Testing**
```bash
# Backend tests
cd src/backend && dotnet test

# Frontend tests
cd src/frontend && ng test

# E2E tests
cd src/frontend && ng e2e
```

## 🚀 Deployment

### **Azure Deployment**
```bash
# Deploy infrastructure
az deployment group create --resource-group rg-techcorp --template-file infra/main.bicep

# Deploy application
./scripts/deploy.ps1
```

## 📊 Monitoring & Analytics

- **Application Insights**: Performance monitoring and error tracking
- **Azure Monitor**: Infrastructure monitoring and alerting
- **Custom Dashboards**: Business metrics and KPI tracking
- **Audit Logs**: Complete user activity tracking

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

For support and questions:
- 📧 Email: support@techcorp.com
- 📖 Documentation: [./docs](./docs)
- 🐛 Issues: [GitHub Issues](https://github.com/techcorp/project-manager/issues)

---

**Built with ❤️ by TechCorp Development Team**
