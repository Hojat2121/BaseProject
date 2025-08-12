import { Injectable } from '@angular/core';
import { ResponseModel, ShowModalModel, EntityMultiRecordIDModel } from 'src/app/shared/public-models'

import { MainPageModel } from '../models'
//import { SfnModalService, SfnServerPortService } from 'src/app/shared/public-service';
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

