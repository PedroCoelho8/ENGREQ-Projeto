import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CriarOfertaComponent } from './criar-oferta.component';

describe('CriarOfertaComponent', () => {
  let component: CriarOfertaComponent;
  let fixture: ComponentFixture<CriarOfertaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CriarOfertaComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CriarOfertaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
