import { Injectable } from '@angular/core';
import { MainPageModel } from '../models'
import { SfnModalService, SfnServerPortService } from '../../../../shared/public-service';


@Injectable({
  providedIn: 'root'
})
export class MainPageService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private sfnModalService: SfnModalService,
  ) { }


}

