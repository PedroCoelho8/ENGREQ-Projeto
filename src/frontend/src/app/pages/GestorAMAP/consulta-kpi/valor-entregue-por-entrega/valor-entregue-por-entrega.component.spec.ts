import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ValorEntreguePorEntregaComponent } from './valor-entregue-por-entrega.component';

describe('ValorEntreguePorEntregaComponent', () => {
  let component: ValorEntreguePorEntregaComponent;
  let fixture: ComponentFixture<ValorEntreguePorEntregaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ValorEntreguePorEntregaComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ValorEntreguePorEntregaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
