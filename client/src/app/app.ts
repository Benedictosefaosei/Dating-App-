import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit{
  
  private http = inject(HttpClient);
  protected readonly title = signal('Dating App');

  ngOnInit(): void {
    this.http.get('https://localhost:5001/api/members').subscribe({
      next: response => console.log('This is the response', response),
      error: error => console.log('This is the error', error),
      complete: () => console.log('Completed the http request')
    })
  }
}
