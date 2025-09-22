import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CriarOfertaProdutoComponent } from './criar-oferta-produto.component';

describe('CriarOfertaProdutoComponent', () => {
  let component: CriarOfertaProdutoComponent;
  let fixture: ComponentFixture<CriarOfertaProdutoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CriarOfertaProdutoComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CriarOfertaProdutoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
