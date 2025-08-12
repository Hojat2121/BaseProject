import { Component, OnInit, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';

@Component({
  selector: 'sfn-toolbar',
  standalone: true,
  imports: [CommonModule, NzToolTipModule],
  templateUrl: './sfn-toolbar.component.html',
  styleUrls: ['./sfn-toolbar.component.css']
})
export class SfnToolbarComponent implements OnInit {

  @Input() toolbars: any = [];

  constructor() { }

  ngOnInit() { }
}
