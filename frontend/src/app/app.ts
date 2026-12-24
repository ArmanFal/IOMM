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

  workOrder = {
    facilityID: 1,
    assignedByid: 1,
    assignedtoid: 1,
    priority: 'Medium',
    status: 'Assigned',
    description: 'Inspect conveyor belt for fault'
  };

  getAllEmployeeNames(): void {
    this.http.get('http://localhost:5120/test/employees/names',
      {}).subscribe(response => {
        console.log(response);
    })
  }

  workOrders: unknown[] = [];

  GetAllWorkOrder(): void
  {
    this.http
      .get<unknown[]>('http://localhost:5120/api/workorder/retrieve')
      .subscribe(data => this.getAllWorkOrders(data));
  }

  private getAllWorkOrders(data: unknown[]): void {
    this.workOrders = data;

    if (data.length === 0) {
      console.log("No Orders were found!");
    } else {
      console.log("Hi");
    }
  }

  createWorkOrder(): void {
    this.http.post(
      'http://localhost:5120/test/workorders',
      this.workOrder
    ).subscribe(response => {
      console.log(response);
    });
  }

  // Backend port is http://localhost:5120
  // constructor() {
  //   this.http.get('http://localhost:5120/api/test', {
  //     responseType: 'text'
  //   }).subscribe(response => {
  //     console.log(response);
  //   });
  // }
}
