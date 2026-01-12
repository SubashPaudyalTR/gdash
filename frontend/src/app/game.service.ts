import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { BehaviorSubject, Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { environment } from '../environments/environment';
import { GameState, Level, Player, Obstacle } from './models/game.models';
import { LevelsService } from './services/levels.service';

@Injectable({
  providedIn: 'root'
})
export class GameService {
  public gameState = new BehaviorSubject<GameState>(GameState.MENU);
  public currentLevel = new BehaviorSubject<Level | null>(null);
  public player = new BehaviorSubject<Player | null>(null);
  public playerName = new BehaviorSubject<string>('');
  public highScore = new BehaviorSubject<number>(0);
  public leaderboard = new BehaviorSubject<any[]>([]);

  private lastTime: number = 0;
  private animationFrameId: number | null = null;
  private isBrowser: boolean;
  private apiUrl = `${environment.apiBaseUrl}/leaderboard`;

  constructor(
    private levelsService: LevelsService,
    private http: HttpClient,
    @Inject(PLATFORM_ID) platformId: Object
  ) {
    this.isBrowser = isPlatformBrowser(platformId);
    if (this.isBrowser) {
      const savedName = localStorage.getItem('playerName');
      if (savedName) {
        this.playerName.next(savedName);
        this.loadHighScore(savedName);
      }
      this.loadLeaderboard();
    }
  }

  setPlayerName(name: string): void {
    this.playerName.next(name);
    if (this.isBrowser) {
      localStorage.setItem('playerName', name);
    }
    this.loadHighScore(name);
  }

  loadHighScore(name: string): void {
    if (!name) return;
    const encodedName = encodeURIComponent(name);
    this.http.get<number>(`${this.apiUrl}/player/${encodedName}/highest`).subscribe({
      next: (score) => {
        this.highScore.next(score || 0);
      },
      error: (err) => console.error('Error loading high score:', err)
    });
  }

  loadLeaderboard(): void {
    this.http.get<any>(`${this.apiUrl}/top`).subscribe({
      next: (res) => {
        this.leaderboard.next(res.entries || []);
      },
      error: (err) => console.error('Error loading leaderboard:', err)
    });
  }

  submitScore(score: number): void {
    if (!this.isBrowser) return;
    const name = this.playerName.value;
    if (!name) return;

    this.http.post(`${this.apiUrl}/scores`, {
      levelId: '1',
      playerName: name,
      score: score
    }).subscribe({
      next: () => {
        this.loadHighScore(name);
        this.loadLeaderboard();
      },
      error: (err) => {
        console.error('Error submitting score:', err);
        // Even if submission fails, reload high score to stay in sync
        this.loadHighScore(name);
      }
    });
  }

  getGameState(): Observable<GameState> {
    return this.gameState.asObservable();
  }

  getCurrentLevel(): Observable<Level | null> {
    return this.currentLevel.asObservable();
  }

  getPlayer(): Observable<Player | null> {
    return this.player.asObservable();
  }

  startGame(levelId: string): void {
    if (!this.isBrowser) return;
    this.gameState.next(GameState.LOADING);
    this.levelsService.getLevel(levelId).subscribe({
      next: (level) => {
        this.initGame(level);
        this.gameState.next(GameState.PLAYING);
        this.startLoop();
      },
      error: (err) => {
        console.error('Failed to load level:', err);
        this.gameState.next(GameState.MENU);
      }
    });
  }

  private initGame(level: Level): void {
    this.currentLevel.next(level);
    // Start player right on the first platform
    this.player.next({
      x: 100,
      y: 530, // 560 (platform y) - 30 (player h)
      w: 30,
      h: 30,
      vy: 0,
      isOnGround: true,
      isDead: false,
      score: 0
    });
    if (this.isBrowser) {
      this.lastTime = performance.now();
    }
  }

  private startLoop(): void {
    if (!this.isBrowser) return;
    if (this.animationFrameId) {
      cancelAnimationFrame(this.animationFrameId);
    }
    this.lastTime = performance.now();
    const loop = (time: number) => {
      const dt = Math.min((time - this.lastTime) / 1000, 0.1); // Cap dt to prevent massive jumps
      this.lastTime = time;

      if (this.gameState.value === GameState.PLAYING) {
        this.update(dt);
      }

      this.animationFrameId = requestAnimationFrame(loop);
    };
    this.animationFrameId = requestAnimationFrame(loop);
  }

  private update(dt: number): void {
    const player = this.player.value;
    const level = this.currentLevel.value;

    if (!player || !level) return;

    // Movement
    player.x += level.playerSpeed * dt;
    player.vy += level.gravity * dt;
    player.y += player.vy * dt;

    // Collision Detection
    player.isOnGround = false;
    for (const obs of level.obstacles) {
      if (this.checkCollision(player, obs)) {
        if (obs.hazard) {
          player.isDead = true;
          this.gameState.next(GameState.GAME_OVER);
          this.submitScore(player.score);
          return;
        } else {
          // Platform collision logic
          // If we are moving down and our feet are roughly near the top of the platform
          // we snap to the top.
          if (player.vy >= 0) {
            player.y = obs.y - player.h;
            player.vy = 0;
            player.isOnGround = true;
          }
        }
      }
    }

    // Death by falling - disabled as per requirements for this level
    // if (player.y > 1000) { ... }

    // Victory
    const lastObstacle = level.obstacles[level.obstacles.length - 1];
    if (player.x > lastObstacle.x + lastObstacle.w) {
      this.gameState.next(GameState.VICTORY);
      this.submitScore(player.score);
    }

    player.score = Math.floor(player.x - 100);

    // Global Safety Net: The player should never fall below the base floor level (560)
    // Floor Y is 560, player height is 30, so player.y should be <= 530
    const baseFloorY = 560;
    if (player.y + player.h > baseFloorY) {
        player.y = baseFloorY - player.h;
        player.vy = 0;
        player.isOnGround = true;
    }

    this.player.next({ ...player });
  }

  private checkCollision(p: Player, o: Obstacle): boolean {
    return p.x < o.x + o.w &&
           p.x + p.w > o.x &&
           p.y < o.y + o.h &&
           p.y + p.h > o.y;
  }

  jump(): void {
    const player = this.player.value;
    const level = this.currentLevel.value;
    if (player && level && player.isOnGround && !player.isDead) {
      player.vy = level.jumpVelocity;
      player.isOnGround = false;
      this.player.next({ ...player });
    } else {
      console.log('Jump attempt failed:', { playerOnGround: player?.isOnGround, playerDead: player?.isDead });
    }
  }

  reset(): void {
    this.gameState.next(GameState.MENU);
    if (this.isBrowser && this.animationFrameId) {
      cancelAnimationFrame(this.animationFrameId);
    }
  }
}

