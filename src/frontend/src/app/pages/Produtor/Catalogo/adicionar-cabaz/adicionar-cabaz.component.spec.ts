import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdicionarCabazComponent } from './adicionar-cabaz.component';

describe('AdicionarCabazComponent', () => {
  let component: AdicionarCabazComponent;
  let fixture: ComponentFixture<AdicionarCabazComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdicionarCabazComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdicionarCabazComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
