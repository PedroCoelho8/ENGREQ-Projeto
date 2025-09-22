import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SubscricoesComponent } from './subscricoes.component';

describe('SubscricoesComponent', () => {
  let component: SubscricoesComponent;
  let fixture: ComponentFixture<SubscricoesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SubscricoesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SubscricoesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
