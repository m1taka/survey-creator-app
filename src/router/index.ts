// Router Configuration
import { createRouter, createWebHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    redirect: '/surveys'
  },
  {
    path: '/surveys',
    name: 'SurveyList',
    component: () => import('@presentation/components/SurveyList.vue'),
    meta: {
      title: 'Surveys'
    }
  },
  {
    path: '/surveys/create',
    name: 'SurveyCreate',
    component: () => import('@presentation/components/SurveyForm.vue'),
    meta: {
      title: 'Create Survey'
    }
  },
  {
    path: '/surveys/:id',
    name: 'SurveyDetail',
    component: () => import('@presentation/components/SurveyDetail.vue'),
    meta: {
      title: 'Survey Details'
    }
  },
  {
    path: '/surveys/:id/edit',
    name: 'SurveyEdit',
    component: () => import('@presentation/components/SurveyForm.vue'),
    meta: {
      title: 'Edit Survey'
    }
  },
  {
    path: '/:pathMatch(.*)*',
    name: 'NotFound',
    component: () => import('@presentation/components/NotFound.vue'),
    meta: {
      title: '404 Not Found'
    }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  document.title = (to.meta.title as string) || 'Survey Creator'
  next()
})

export default router
