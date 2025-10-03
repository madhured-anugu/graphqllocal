import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GraphQLService, AppStatus } from './graphql.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container">
      <div class="header">
        <h1>BWO-24 Application (2024)</h1>
        <div class="status-indicator" [class.online]="isOnline" [class.offline]="!isOnline">
          {{ isOnline ? 'ONLINE' : 'OFFLINE' }}
        </div>
      </div>

      <div class="content">
        <div class="current-status" *ngIf="currentStatus">
          <h2>Current System Status</h2>
          <div class="status-grid">
            <div class="status-item">
              <label>BWO-24 (2024):</label>
              <span [class]="'status-' + currentStatus.bwo24">{{ currentStatus.bwo24 }}</span>
            </div>
            <div class="status-item">
              <label>BWO-25 (2025):</label>
              <span [class]="'status-' + currentStatus.bwo25">{{ currentStatus.bwo25 }}</span>
            </div>
            <div class="status-item">
              <label>Current Streaming:</label>
              <span class="streaming">{{ currentStatus.currentStreaming || 'None' }}</span>
            </div>
            <div class="status-item">
              <label>Companion:</label>
              <span [class]="'status-' + currentStatus.companion">{{ currentStatus.companion }}</span>
            </div>
          </div>
        </div>

        <div class="controls">
          <button 
            *ngIf="!isOnline" 
            (click)="goOnline()" 
            class="btn btn-primary">
            Go Online
          </button>
          
          <button 
            *ngIf="isOnline" 
            (click)="logout()" 
            class="btn btn-danger">
            Logout
          </button>
        </div>

        <div class="info-panel">
          <h3>BWO-24 Rules:</h3>
          <ul>
            <li>When BWO-24 comes online and BWO-25 is offline → Set status to active and streaming to "bwo-24"</li>
            <li>When BWO-24 comes online and BWO-25 is already online → Set BWO-24 to active but BWO-25 keeps streaming (newer year priority)</li>
            <li>When logout → Set BWO-24 to inactive and clear streaming if BWO-24 was streaming</li>
          </ul>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .container {
      max-width: 800px;
      margin: 0 auto;
      padding: 20px;
      font-family: Arial, sans-serif;
    }

    .header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      border-bottom: 2px solid #007acc;
      padding-bottom: 10px;
      margin-bottom: 20px;
    }

    .header h1 {
      color: #007acc;
      margin: 0;
    }

    .status-indicator {
      padding: 8px 16px;
      border-radius: 4px;
      font-weight: bold;
      font-size: 14px;
    }

    .status-indicator.online {
      background-color: #4caf50;
      color: white;
    }

    .status-indicator.offline {
      background-color: #f44336;
      color: white;
    }

    .current-status {
      background-color: #f5f5f5;
      padding: 20px;
      border-radius: 8px;
      margin-bottom: 20px;
    }

    .status-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 15px;
      margin-top: 15px;
    }

    .status-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 10px;
      background-color: white;
      border-radius: 4px;
      border: 1px solid #ddd;
    }

    .status-item label {
      font-weight: bold;
    }

    .status-active {
      color: #4caf50;
      font-weight: bold;
    }

    .status-inactive {
      color: #f44336;
      font-weight: bold;
    }

    .streaming {
      color: #ff9800;
      font-weight: bold;
    }

    .controls {
      text-align: center;
      margin: 30px 0;
    }

    .btn {
      padding: 12px 24px;
      border: none;
      border-radius: 4px;
      font-size: 16px;
      font-weight: bold;
      cursor: pointer;
      transition: background-color 0.3s;
    }

    .btn-primary {
      background-color: #007acc;
      color: white;
    }

    .btn-primary:hover {
      background-color: #005fa3;
    }

    .btn-danger {
      background-color: #f44336;
      color: white;
    }

    .btn-danger:hover {
      background-color: #d32f2f;
    }

    .info-panel {
      background-color: #e3f2fd;
      padding: 20px;
      border-radius: 8px;
      border-left: 4px solid #007acc;
    }

    .info-panel h3 {
      margin-top: 0;
      color: #007acc;
    }

    .info-panel ul {
      margin: 10px 0;
    }

    .info-panel li {
      margin: 8px 0;
      line-height: 1.4;
    }
  `]
})
export class AppComponent implements OnInit, OnDestroy {
  currentStatus: AppStatus | null = null;
  isOnline = false;
  private subscription: Subscription = new Subscription();

  constructor(private graphqlService: GraphQLService) {}

  ngOnInit(): void {
    // Subscribe to status changes
    this.subscription.add(
      this.graphqlService.status$.subscribe(status => {
        if (status) {
          this.currentStatus = status;
          this.isOnline = status.bwo24 === 'active';
        }
      })
    );
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  async goOnline(): Promise<void> {
    if (!this.currentStatus) return;

    // BWO-24 logic: Check if BWO-25 is online
    const isBwo25Online = this.currentStatus.bwo25 === 'active';
    
    if (!isBwo25Online) {
      // If BWO-25 is not online, BWO-24 gets streaming priority
      const updatedStatus: AppStatus = {
        ...this.currentStatus,
        bwo24: 'active',
        currentStreaming: 'bwo-24'
      };
      await this.graphqlService.updateCompleteStatus(updatedStatus);
    } else {
      // If BWO-25 is online, just set BWO-24 to active (BWO-25 keeps streaming - newer year priority)
      await this.graphqlService.updateBwo24Status('active');
    }
  }

  async logout(): Promise<void> {
    if (!this.currentStatus) return;

    // Set BWO-24 to inactive
    await this.graphqlService.updateBwo24Status('inactive');
    
    // If BWO-24 was streaming, clear the streaming
    if (this.currentStatus.currentStreaming === 'bwo-24') {
      await this.graphqlService.updateCurrentStreaming('');
    }
  }
}
