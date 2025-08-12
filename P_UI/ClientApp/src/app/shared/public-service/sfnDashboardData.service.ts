import { Injectable } from '@angular/core';
import { SfnServerPortService } from '.';

@Injectable({
  providedIn: 'root'
})

export class SfnDashboardDataService {
  constructor(private sfnServerPortService: SfnServerPortService) { }


  getDashboardData() {
    return this.sfnServerPortService.post('/api/PublicSystem/DashboardData/GetDashboardData', {},false);
  }

}
