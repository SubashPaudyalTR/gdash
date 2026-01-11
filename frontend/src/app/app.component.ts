import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HealthService } from './health.service';
import { CommonModule } from '@angular/common';
import { GameCanvasComponent } from './game/game-canvas/game-canvas.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule, GameCanvasComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  title = 'frontend';
  backendStatus: string = 'Checking...';
  isBackendHealthy: boolean = false;

  constructor(private healthService: HealthService) {}

  ngOnInit(): void {
    this.healthService.getHealth().subscribe({
      next: (response) => {
        this.backendStatus = 'Backend Connected: ' + response.status;
        this.isBackendHealthy = true;
      },
      error: (error) => {
        this.backendStatus = 'Backend Connection Failed';
        this.isBackendHealthy = false;
        console.error('Backend connection error:', error);
      }
    });
  }
}
