import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ValorEntreguePorPeriodoComponent } from './valor-entregue-por-periodo.component';

describe('ValorEntreguePorPeriodoComponent', () => {
  let component: ValorEntreguePorPeriodoComponent;
  let fixture: ComponentFixture<ValorEntreguePorPeriodoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ValorEntreguePorPeriodoComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ValorEntreguePorPeriodoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
