import { trigger, state, style, transition, animate } from '@angular/animations';

export const fadeSlideAnimation = trigger('fadeSlide', [
  // حالت state-based برای hidden / visible (مثل [hidden])
  state('visible', style({
    opacity: 1,
    transform: 'translateY(0)',
    height: '*',
    paddingTop: '*',
    paddingBottom: '*',
    marginTop: '*',
    marginBottom: '*',
    overflow: 'hidden',
  })),
  state('hidden', style({
    opacity: 0,
    transform: 'translateY(-10px)',
    height: '0px',
    paddingTop: '0px',
    paddingBottom: '0px',
    marginTop: '0px',
    marginBottom: '0px',
    overflow: 'hidden',
  })),

  // برای ngIf: انیمیشن ورود و خروج (:enter / :leave)
  transition(':enter', [
    style({ opacity: 0, transform: 'translateY(-10px)', height: '0px', overflow: 'hidden' }),
    animate('500ms cubic-bezier(0.4,0,0.2,1)',
      style({ opacity: 1, transform: 'translateY(0)', height: '*', overflow: 'hidden' }))
  ]),
  transition(':leave', [
    animate('500ms cubic-bezier(0.4,0,0.2,1)',
      style({ opacity: 0, transform: 'translateY(-10px)', height: '0px', overflow: 'hidden' }))
  ]),

  // تغییر بین state hidden و visible
  transition('visible <=> hidden', animate('500ms cubic-bezier(0.4,0,0.2,1)'))
]);


//[@fadeSlide] = "mainModel.isNtoN ? 'visible' : 'hidden'"

  //*ngIf="mainModel.isNtoN" [@fadeSlide] = "'visible'"
