import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {Observable} from 'rxjs';

export interface DashboardItem
{
  name: string;
  icon: string;
  route: string;
  permission: string;
}

@Injectable( {providedIn: 'root'} )

export class DashboardService
{
  private http = inject(HttpClient);
  getTools() : Observable<DashboardItem[]>
  {
    return this.http.get<DashboardItem[]>
    (
      '/api/employee/dashboard/tools',
    );
  }
}
