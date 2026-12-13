import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { inject } from '@angular/core';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})

export class App {
  protected readonly title = signal('frontend');
  private http = inject(HttpClient);
  constructor() {
    this.http.get('http://localhost:5120/api/test', {
      responseType: 'text'
    }).subscribe(response => {
      console.log(response);
    });
  }
}
