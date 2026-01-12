# YuVi GDash

A Geometry Dash-inspired auto-runner game built with Angular and .NET Core.

## Overview

YuVi GDash is a side-scrolling platformer where players control a black square that automatically runs through a level filled with obstacles. Jump to avoid spikes and survive as long as possible to achieve a high score.

### Features (Stage 1 MVP)
- Single curated level with auto-runner mechanics
- HTML5 Canvas 2D rendering at 60 FPS
- Jump controls (Space/Click/Touch)
- Persistent leaderboard (PostgreSQL)
- Score tracking based on distance traveled (pixels)
- Responsive death/restart flow
- Top 10 global rankings

## Theme & Visuals
- **Background**: Red and white geometric patterns
- **Player**: Black square
- **Obstacles**: Black spikes and platforms
- **HUD**: Minimalist white text with red accents

## Tech Stack

### Frontend
- **Framework**: Angular 18
- **Runtime**: Node 20 LTS
- **Rendering**: HTML5 Canvas 2D with requestAnimationFrame
- **Language**: TypeScript (strict mode)
- **Testing**: Jest (unit), Playwright (E2E)
- **Code Quality**: ESLint, Prettier, EditorConfig

### Backend
- **Framework**: .NET 8 (ASP.NET Core Web API)
- **Database**: PostgreSQL 16 (via Docker)
- **ORM**: Entity Framework Core with Npgsql
- **API Docs**: Swagger/OpenAPI
- **Testing**: xUnit (unit & integration)

### Infrastructure
- **Containerization**: Docker Compose for PostgreSQL
- **CI/CD**: GitHub Actions
- **Version Control**: Git with conventional commits

## Architecture

### Frontend Structure
```
frontend/
├── src/
│   ├── app/
│   │   ├── core/          # Services, guards, interceptors
│   │   │   ├── services/
│   │   │   │   ├── game.service.ts
│   │   │   │   ├── leaderboard.service.ts
│   │   │   │   └── audio.service.ts
│   │   ├── game/          # Game engine
│   │   │   ├── components/
│   │   │   │   └── game-canvas.component.ts
│   │   │   ├── engine/
│   │   │   │   ├── game-loop.ts
│   │   │   │   ├── physics.ts
│   │   │   │   ├── collision.ts
│   │   │   │   ├── entities/
│   │   │   │   └── renderer.ts
│   │   ├── ui/            # UI components
│   │   │   ├── hud/
│   │   │   ├── menu/
│   │   │   └── leaderboard/
│   │   └── app.component.ts
│   ├── assets/
│   └── environments/
```

### Backend Structure
```
backend/
├── YuViDash.Api/         # Web API project
│   ├── Controllers/
│   │   ├── HealthController.cs
│   │   ├── LevelsController.cs
│   │   └── LeaderboardController.cs
│   ├── DTOs/
│   ├── Services/
│   ├── Data/
│   │   └── YuViDashDbContext.cs
│   ├── Migrations/
│   └── Program.cs
├── YuViDash.Domain/      # Domain models
│   ├── Entities/
│   │   ├── Score.cs
│   │   └── Level.cs
│   └── Interfaces/
└── YuViDash.Tests/       # Test projects
    ├── Unit/
    └── Integration/
```

## Database Schema

### scores table
```sql
CREATE TABLE scores (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    level_id TEXT NOT NULL,
    player_name VARCHAR(10) NOT NULL CHECK (player_name ~ '^[A-Za-z0-9]+$'),
    score INTEGER NOT NULL CHECK (score >= 0),
    duration_ms INTEGER,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_scores_ranking ON scores (level_id, score DESC, created_at ASC);
```

**Retention Policy**: Keep only top 10 scores per level (auto-pruned after each insert).

## API Endpoints

### Health
- `GET /api/health`
  - Response: `{ status: "ok", version: "1.0.0", db: "ok" }`

### Levels
- `GET /api/levels`
  - Returns list of available levels
  - Response: `[{ id: "1", name: "Intro" }]`

- `GET /api/levels/{id}`
  - Returns level definition with obstacles
  - Response: `{ gravity, playerSpeed, tileSize, obstacles: [...] }`

### Leaderboard
- `GET /api/leaderboard/top?levelId=1&limit=10`
  - Returns top scores for a level
  - Response: `{ levelId, total, entries: [{ rank, playerName, score, createdAt }] }`

- `POST /api/leaderboard/scores`
  - Submit a new score
  - Request: `{ levelId, playerName, score, durationMs?, clientBuild? }`
  - Validation:
    - playerName: 1-10 alphanumeric characters only
    - score: >= 0 (pixels)
    - Basic profanity filter applied
  - Response: `{ id, rank, accepted: true }`

## Gameplay Mechanics

### Player
- Black square entity
- Constant horizontal speed (auto-runner)
- Gravity applied continuously
- Jump impulse on input (Space/Click/Touch)
- Can only jump when on ground

### Obstacles
- **Platforms**: Black rectangular surfaces (safe to land on)
- **Spikes**: Black triangular hazards (cause death on contact)

### Scoring
- Score = distance traveled in pixels (X-axis)
- Displayed live in HUD
- Frozen on death
- Submitted to leaderboard with player name

### Physics
- Fixed timestep (1/60s) for consistent behavior
- AABB collision detection
- Terminal velocity cap
- Delta time smoothing for render interpolation

## Local Development

### Prerequisites
- Node 20 LTS
- .NET 8 SDK
- Docker Desktop
- Git

### Setup

1. **Clone repository**
   ```bash
   git clone <repository-url>
   cd gdash
   ```

2. **Start PostgreSQL**
   ```bash
   docker compose up -d
   ```

3. **Backend setup**
   ```bash
   cd backend/YuViDash.Api
   dotnet restore
   dotnet ef database update
   dotnet run
   ```
   Backend runs at: http://localhost:5000 (HTTP), https://localhost:5001 (HTTPS)
   Swagger UI: http://localhost:5000/swagger

4. **Frontend setup**
   ```bash
   cd frontend
   npm install
   ng serve --open
   ```
   Frontend runs at: http://localhost:4200

### Docker Services

**PostgreSQL**
- Host: localhost
- Port: 5432
- Database: yuvdash
- User: yuvdash
- Password: yuvdash

Connection string: `Host=localhost;Port=5432;Database=yuvdash;Username=yuvdash;Password=yuvdash`

### Testing

**Frontend**
```bash
cd frontend
npm run lint        # ESLint
npm run format      # Prettier
npm test            # Jest unit tests
npm run e2e         # Playwright E2E
npm run build       # Production build
```

**Backend**
```bash
cd backend
dotnet format       # Code formatting
dotnet test         # Run all tests
dotnet build -c Release
```

## Development Guidelines

### Code Standards
- **TypeScript**: Strict mode enabled, ESLint + Prettier
- **C#**: StyleCop analyzers, dotnet format
- **Commits**: Conventional commits format
  - `feat:` new features
  - `fix:` bug fixes
  - `docs:` documentation
  - `test:` testing
  - `refactor:` code refactoring
  - `chore:` maintenance

### Git Workflow
1. Create feature branch from `main`
2. Make changes with conventional commits
3. Run tests locally
4. Push and create PR
5. CI must pass before merge

### Performance Targets
- 60 FPS on desktop browsers (Chrome/Edge)
- Canvas render budget: 1-2ms per frame
- Physics update: <1ms per frame
- Memory: Stable (no leaks), object pooling for entities

## Milestones

- [x] **M0**: Planning and architecture finalized
- [ ] **M1**: Repo scaffolding, Docker, CI, basic endpoints
- [ ] **M2**: Canvas engine, player movement, collision system
- [ ] **M3**: Scoring, HUD, death/restart flow
- [ ] **M4**: Leaderboard endpoints with validation and pruning
- [ ] **M5**: Frontend leaderboard UI and submission
- [ ] **M6**: Testing, performance pass, documentation

## Architecture Decisions

### Why PostgreSQL over SQLite?
- More realistic production environment
- Better for learning container orchestration
- Easy Docker Compose setup
- Migration path matches production patterns

### Why Canvas 2D over WebGL?
- Simpler for MVP geometric shapes
- Lower complexity for 2D game
- Better browser compatibility
- Easier debugging
- WebGL deferred to Stage 2 for effects/particles

### Why No Authentication in Stage 1?
- MVP focused on core gameplay
- Simplified leaderboard submissions
- Local development target only
- Auth and anti-cheat planned for Stage 2

### Why Keep Only Top 10 Scores?
- Simplified data management for MVP
- Reduces storage concerns
- Focuses on competitive aspect
- Enough to showcase leaderboard functionality

### Why Alphanumeric Names Only?
- Prevents special character exploits
- Simplifies validation
- Reduces profanity filter complexity
- Professional leaderboard appearance

## Future Enhancements (Stage 2+)

- User authentication and accounts
- Multiple levels and level editor
- Advanced anti-cheat (server-side validation)
- WebGL rendering with particle effects
- Sound effects and background music
- Mobile responsive design
- Social features (share scores)
- Global and friend leaderboards
- Replay system
- Custom skins/themes
- Achievement system
- Cloud deployment (Azure/AWS)

## License

MIT

## Contributors

[To be added]

---

**Game Name**: YuVi GDash  
**Version**: 1.0.0-alpha  
**Status**: MVP Development
