import {Component, inject, OnInit, signal } from '@angular/core';
import {DashboardService, type DashboardItem} from '../dashboard.service';

@Component({
  imports: [],
  selector: 'app-user',
  styleUrl: './user.css',
  templateUrl: './user.html',
})

export class User implements OnInit
{
  private dashboardService: DashboardService = inject(DashboardService);

  dashboardItems = signal<DashboardItem[]>([]);

  ngOnInit()
  {
    this.dashboardService.getTools().subscribe
    (
      {
        next: (items) =>
        {
          this.populateDashboard(items)
          console.log('Dashboard Items:', this.dashboardItems);
        },
        error:(error) => console.log(error)
      }
    );
  }
  private populateDashboard(items: DashboardItem[]): void
  {
    this.dashboardItems.set(items);
  }

}
