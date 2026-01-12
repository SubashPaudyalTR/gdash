import { Component, ElementRef, ViewChild, AfterViewInit, HostListener, OnDestroy, Inject, PLATFORM_ID } from '@angular/core';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { GameService } from '../../game.service';
import { GameState, Player, Level } from '../../models/game.models';
import { Observable, Subscription } from 'rxjs';

@Component({
  selector: 'app-game-canvas',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './game-canvas.component.html',
  styleUrl: './game-canvas.component.css'
})
export class GameCanvasComponent implements AfterViewInit, OnDestroy {
  @ViewChild('gameCanvas') canvasRef!: ElementRef<HTMLCanvasElement>;
  
  gameState$: Observable<GameState>;
  player$: Observable<Player | null>;
  level$: Observable<Level | null>;
  playerName$: Observable<string>;
  highScore$: Observable<number>;
  leaderboard$: Observable<any[]>;
  
  private ctx!: CanvasRenderingContext2D;
  private subs = new Subscription();
  private animationFrameId: number | null = null;
  private isBrowser: boolean;

  constructor(
    private gameService: GameService,
    @Inject(PLATFORM_ID) platformId: Object
  ) {
    this.isBrowser = isPlatformBrowser(platformId);
    this.gameState$ = this.gameService.getGameState();
    this.player$ = this.gameService.getPlayer();
    this.level$ = this.gameService.getCurrentLevel();
    this.playerName$ = this.gameService.playerName.asObservable();
    this.highScore$ = this.gameService.highScore.asObservable();
    this.leaderboard$ = this.gameService.leaderboard.asObservable();
  }

  updatePlayerName(event: Event): void {
    const name = (event.target as HTMLInputElement).value;
    this.gameService.setPlayerName(name);
  }

  ngAfterViewInit(): void {
    if (this.isBrowser) {
      this.ctx = this.canvasRef.nativeElement.getContext('2d')!;
      this.startRenderLoop();
    }
  }

  ngOnDestroy(): void {
    this.subs.unsubscribe();
    if (this.animationFrameId) {
      cancelAnimationFrame(this.animationFrameId);
    }
  }

  @HostListener('window:keydown', ['$event'])
  handleKeyDown(event: KeyboardEvent): void {
    if (!this.isBrowser) return;
    if (event.code === 'Space' || event.key === ' ' || event.code === 'ArrowUp' || event.key === 'ArrowUp') {
      console.log('Jump key pressed:', event.code);
      this.onJump();
      event.preventDefault();
    }
  }

  onStart(): void {
    this.gameService.startGame('1');
  }

  onMenu(): void {
    this.gameService.reset();
  }

  onJump(): void {
    this.gameService.jump();
  }

  private startRenderLoop(): void {
    const render = () => {
      this.draw();
      this.animationFrameId = requestAnimationFrame(render);
    };
    this.animationFrameId = requestAnimationFrame(render);
  }

  private draw(): void {
    const canvas = this.canvasRef.nativeElement;
    const ctx = this.ctx;
    
    // Clear canvas
    ctx.fillStyle = '#fff';
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    const level = this.gameService.currentLevel.value; // Accessing for drawing
    const player = this.gameService.player.value;

    if (!level || !player) {
      // Draw background stripes when no game active
      this.drawBackground(ctx, canvas, 0);
      return;
    }

    const offsetX = player.x - 100;

    // 1. Draw Background (stripes)
    this.drawBackground(ctx, canvas, offsetX);

    // 2. Draw Obstacles
    for (const obs of level.obstacles) {
      const screenX = obs.x - offsetX;
      if (screenX + obs.w < 0 || screenX > canvas.width) continue;

      if (obs.type === 'platform') {
        ctx.fillStyle = '#000';
        ctx.fillRect(screenX, obs.y, obs.w, obs.h);
      } else if (obs.type === 'spike') {
        ctx.fillStyle = '#000';
        ctx.beginPath();
        ctx.moveTo(screenX, obs.y + obs.h);
        ctx.lineTo(screenX + obs.w / 2, obs.y);
        ctx.lineTo(screenX + obs.w, obs.y + obs.h);
        ctx.closePath();
        ctx.fill();
      }
    }

    // 3. Draw Player
    ctx.fillStyle = '#000';
    ctx.fillRect(100, player.y, player.w, player.h);
    
    // Rotation effect when jumping
    if (!player.isOnGround) {
        // We could add rotation here later
    }
  }

  private drawBackground(ctx: CanvasRenderingContext2D, canvas: HTMLCanvasElement, offsetX: number): void {
    const stripeWidth = 200;
    const floorY = 560; // Standard floor level
    const startIdx = Math.floor(offsetX / stripeWidth);
    const endIdx = startIdx + Math.ceil(canvas.width / stripeWidth) + 1;

    for (let i = startIdx; i <= endIdx; i++) {
      ctx.fillStyle = i % 2 === 0 ? '#ff0000' : '#ffffff';
      // Only draw background stripes above the floor level to prevent "lines going down"
      ctx.fillRect(i * stripeWidth - offsetX, 0, stripeWidth, floorY);
    }

    // Draw solid black ground across the entire viewable area
    ctx.fillStyle = '#000';
    ctx.fillRect(0, floorY, canvas.width, canvas.height - floorY);
  }
}

