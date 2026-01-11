export interface Level {
  id: string;
  name: string;
  gravity: number;
  playerSpeed: number;
  jumpVelocity: number;
  tileSize: number;
  obstacles: Obstacle[];
}

export interface Obstacle {
  x: number;
  y: number;
  w: number;
  h: number;
  type: 'platform' | 'spike';
  hazard: boolean;
}

export interface Player {
  x: number;
  y: number;
  w: number;
  h: number;
  vy: number;
  isOnGround: boolean;
  isDead: boolean;
  score: number;
}

export enum GameState {
  MENU = 'MENU',
  LOADING = 'LOADING',
  PLAYING = 'PLAYING',
  GAME_OVER = 'GAME_OVER',
  VICTORY = 'VICTORY'
}


