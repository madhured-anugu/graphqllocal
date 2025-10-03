import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

export interface AppStatus {
  id: number;
  companion: string;
  currentStreaming: string;
  bwo24: string;
  bwo25: string;
  lastUpdated: string;
}

@Injectable({
  providedIn: 'root'
})
export class GraphQLService {
  private apiUrl = 'http://localhost:5000/graphql';
  private wsUrl = 'ws://localhost:5000/graphql';
  private statusSubject = new BehaviorSubject<AppStatus | null>(null);
  public status$ = this.statusSubject.asObservable();

  constructor() {
    this.initializeSubscription();
    this.getInitialStatus();
  }

  private async getInitialStatus(): Promise<void> {
    try {
      const query = `
        query {
          status {
            id
            companion
            currentStreaming
            bwo24
            bwo25
            lastUpdated
          }
        }
      `;

      const response = await fetch(this.apiUrl, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ query })
      });

      const result = await response.json();
      if (result.data && result.data.status) {
        this.statusSubject.next(result.data.status);
      }
    } catch (error) {
      console.error('Error fetching initial status:', error);
    }
  }

  private initializeSubscription(): void {
    // Simple WebSocket subscription implementation
    const ws = new WebSocket(this.wsUrl, 'graphql-ws');
    
    ws.onopen = () => {
      console.log('WebSocket connected');
      // Send connection init
      ws.send(JSON.stringify({ type: 'connection_init' }));
    };

    ws.onmessage = (event) => {
      const message = JSON.parse(event.data);
      
      if (message.type === 'connection_ack') {
        // Start subscription
        ws.send(JSON.stringify({
          id: '1',
          type: 'start',
          payload: {
            query: `
              subscription {
                onStatusChanged {
                  id
                  companion
                  currentStreaming
                  bwo24
                  bwo25
                  lastUpdated
                }
              }
            `
          }
        }));
      }

      if (message.type === 'data' && message.payload.data.onStatusChanged) {
        this.statusSubject.next(message.payload.data.onStatusChanged);
      }
    };

    ws.onerror = (error) => {
      console.error('WebSocket error:', error);
    };
  }

  async updateBwo24Status(status: string): Promise<void> {
    try {
      const mutation = `
        mutation {
          updateBwo24Status(status: "${status}") {
            id
            companion
            currentStreaming
            bwo24
            bwo25
            lastUpdated
          }
        }
      `;

      await fetch(this.apiUrl, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ query: mutation })
      });
    } catch (error) {
      console.error('Error updating BWO-24 status:', error);
    }
  }

  async updateCurrentStreaming(streaming: string): Promise<void> {
    try {
      const mutation = `
        mutation {
          updateCurrentStreaming(status: "${streaming}") {
            id
            companion
            currentStreaming
            bwo24
            bwo25
            lastUpdated
          }
        }
      `;

      await fetch(this.apiUrl, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ query: mutation })
      });
    } catch (error) {
      console.error('Error updating current streaming:', error);
    }
  }

  async updateCompleteStatus(status: AppStatus): Promise<void> {
    try {
      const mutation = `
        mutation {
          updateStatus(input: {
            companion: "${status.companion}",
            currentStreaming: "${status.currentStreaming}",
            bwo24: "${status.bwo24}",
            bwo25: "${status.bwo25}"
          }) {
            id
            companion
            currentStreaming
            bwo24
            bwo25
            lastUpdated
          }
        }
      `;

      await fetch(this.apiUrl, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ query: mutation })
      });
    } catch (error) {
      console.error('Error updating complete status:', error);
    }
  }
}
