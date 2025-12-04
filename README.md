# Domain-Driven Architecture Vue Survey App

A modern survey creation microservice built with Vue.js 3, TypeScript, and Domain-Driven Design principles.

## Architecture

This project follows **Domain-Driven Design (DDD)** architecture with clear separation of concerns:

```
src/
├── domain/              # Business logic and entities
│   └── survey/
│       ├── entities/    # Domain entities (Survey, Question)
│       ├── repositories/# Repository interfaces
│       └── value-objects/# Value objects
├── application/         # Use cases and business orchestration
│   ├── services/        # Application services
│   └── hooks/           # TanStack Query hooks
├── infrastructure/      # External services implementation
│   ├── api/             # API clients
│   ├── http/            # HTTP client
│   └── repositories/    # Repository implementations
└── presentation/        # UI components
    └── components/      # Vue components
```

## Tech Stack

- **Vue 3** with Composition API
- **TypeScript** for type safety
- **Vue Router** for routing
- **TanStack Query** (Vue Query) for data fetching and caching
- **Axios** for HTTP requests
- **Vite** for building and dev server

## Features

- Create, read, update, and delete surveys
- Multiple question types (text, multiple choice, checkbox, rating, date)
- Survey status management (draft, published, archived)
- Responsive UI design
- Type-safe domain models
- Clean architecture with dependency injection

## Getting Started

### Prerequisites

- Node.js 18+ and npm

### Installation

1. Install dependencies:
```bash
npm install
```

2. Start the development server:
```bash
npm run dev
```

3. Build for production:
```bash
npm run build
```

4. Preview production build:
```bash
npm run preview
```

## API Configuration

The application expects a REST API at `http://localhost:3000/api`. Update the base URL in `src/infrastructure/http/HttpClient.ts` if needed.

### API Endpoints

- `GET /api/surveys` - Get all surveys
- `GET /api/surveys/:id` - Get survey by ID
- `POST /api/surveys` - Create new survey
- `PUT /api/surveys/:id` - Update survey
- `DELETE /api/surveys/:id` - Delete survey
- `POST /api/surveys/:id/publish` - Publish survey
- `POST /api/surveys/:id/archive` - Archive survey

## Domain Model

### Survey Entity
- ID (unique identifier)
- Title
- Description
- Questions (array)
- Status (draft, published, archived)
- Created/Updated timestamps

### Question Entity
- ID (unique identifier)
- Text
- Type (text, multiple_choice, checkbox, rating, date)
- Options (for multiple choice/checkbox)
- Required flag
- Order

## Development

### Type Checking

```bash
npm run type-check
```

### Project Structure

- Domain layer is independent of frameworks
- Application layer orchestrates domain logic
- Infrastructure layer handles external dependencies
- Presentation layer contains Vue components

## License

MIT
