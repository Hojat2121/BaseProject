import { trigger, state, style, transition,
    animate, group
} from '@angular/animations';

export const HorizontalDrawerAnimation = 
  trigger('horizontalDrawer', [
    state('right', style({
      //overflow: 'hidden',
      width: '150px',
    })),
    state('left', style({
      opacity: '0',
      //overflow: 'hidden',
      width: '0px',
    })),
    transition('right => left', animate('400ms ease-in-out')),
    transition('left => right', animate('400ms ease-in-out'))
  ])

