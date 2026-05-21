import CategoriesView from "@/views/CategoriesView.vue";
import DashboardView from "@/views/DashboardView.vue";
import ProductView from "@/views/ProductView.vue";
import { createRouter, createWebHistory } from "vue-router";


const routes = [
  {path:'/', component: DashboardView},
  {path: '/products', component: ProductView},
  {path: '/categories', component:CategoriesView }
]


export default createRouter({
  history: createWebHistory(),
  routes
})