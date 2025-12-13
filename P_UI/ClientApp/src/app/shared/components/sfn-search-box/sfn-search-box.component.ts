import { Component, OnInit, Input, Output, EventEmitter, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { AppConfigService } from '../../public-service/sfnAppConfigService';

@Component({
  selector: 'sfn-search-box',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './sfn-search-box.component.html',
  styleUrls: ['./sfn-search-box.component.css']
})
export class SfnSearchBoxComponent implements OnInit {

  constructor(
  ) { }

  ngOnInit() {

  }


  private themeSubscription?: Subscription;

  @Input() placeholder: string = 'جستجو ...';

  @Input('searchValue')
  set searchValue(searchValue: string | null) {
    this.textValue = searchValue;
  };

  @Output() searchValueChange = new EventEmitter<string | null>();

  private timeout: any = null;
  public textValue: string | null = null;

  onkeyup(e: KeyboardEvent) {
    if (this.timeout != null)
      clearTimeout(this.timeout);

    this.timeout = setTimeout(() => {
      if (this.textValue === '') this.textValue = null;
      this.searchValueChange.emit(this.textValue);
    }, 500);
  }

  clearSearchBox() {
    this.textValue = null;
    this.searchValueChange.emit(null);
  }
}
