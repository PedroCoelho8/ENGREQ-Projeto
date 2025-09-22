import { Routes } from '@angular/router';
import { PeriodoSubscricaoComponent } from './pages/GestorAMAP/periodo-subscricao/periodosubscricao.component';
import { CatalogoComponent } from './pages/Produtor/Catalogo/catalogo/catalogo.component';
import { SubscricoesComponent } from './pages/CoProdutor/subscricoes/subscricoes.component';
import { OfertasComponent } from './pages/CoProdutor/ofertas/ofertas.component';
import { PagamentosComponent } from './pages/GestorAMAP/pagamentos/pagamentos.component';
import { EntregasComponent } from './pages/Produtor/entregas/entregas.component';
import { EntregasPorDataComponent } from './pages/Produtor/entregas-por-data/entregas-por-data.component';
import { KpiComponent } from './pages/GestorAMAP/consulta-kpi/kpi/kpi.component';
import { ProfileComponent } from './pages/User/profile/profile.component';
import { CriarOfertaComponent } from './pages/Produtor/criar-oferta/criar-oferta.component';
import { CriarOfertaProdutoComponent } from './pages/Produtor/criar-oferta-produto/criar-oferta-produto.component';
import { CriarOfertaCabazComponent } from './pages/Produtor/criar-oferta-cabaz/criar-oferta-cabaz.component';
import { SubscricaoProdutoComponent } from './pages/CoProdutor/subscricao-produto/subscricao-produto.component';
import { SubscricaoCabazComponent } from './pages/CoProdutor/subscricao-cabaz/subscricao-cabaz.component';
import {NotificacoesComponent} from './pages/CoProdutor/notificacoes/notificacoes.component';
import { LoginComponent } from './pages/Login/login/login.component';
import { LayoutComponent } from './layout/layout.component';
import { AmapComponent } from './pages/Login/amap/amap.component';
import { AdicionarCabazComponent } from './pages/Produtor/Catalogo/adicionar-cabaz/adicionar-cabaz.component';
import { AdicionarProdutoComponent } from './pages/Produtor/Catalogo/adicionar-produto/adicionar-produto.component';

export const routes: Routes = [
    { path: '', redirectTo: 'amap', pathMatch: 'full' }, // Default route
    { path: 'amap', component: AmapComponent },
    { path: 'pagina-inicial', component: LayoutComponent}, // Default route
    { path: 'login', component: LoginComponent },
    { path: 'periodos', component: PeriodoSubscricaoComponent },
    { path: 'ofertas', component: OfertasComponent },
    { path: 'criar-oferta', component: CriarOfertaComponent },
    { path: 'criar-oferta-produto', component: CriarOfertaProdutoComponent },
    { path: 'criar-oferta-cabaz', component: CriarOfertaCabazComponent },
    { path: 'subscricoes', component: SubscricoesComponent},
    { path: 'subscricao-produto/:id', component: SubscricaoProdutoComponent},
    { path: 'subscricao-cabaz/:id', component: SubscricaoCabazComponent},
    { path: 'pagamentos', component: PagamentosComponent},
    { path: 'entregas', component: EntregasComponent},
    { path: 'entregas-por-data/:data', component: EntregasPorDataComponent},
    { path: 'catalogo', component: CatalogoComponent},
    { path: 'adicionar-cabaz', component: AdicionarCabazComponent},
    { path: 'adicionar-produto', component: AdicionarProdutoComponent},
    { path: 'kpi', component: KpiComponent},
    { path: 'profile', component: ProfileComponent},
    { path: 'notificacoes', component: NotificacoesComponent },
];
