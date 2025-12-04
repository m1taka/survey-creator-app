// Application Layer - TanStack Query Hooks
import { useQuery, useMutation, useQueryClient } from '@tanstack/vue-query'
import { surveyService } from '../services/SurveyService.ts'
import type { CreateSurveyRequest, UpdateSurveyRequest } from '@infrastructure/api/SurveyApiClient'

export const SURVEY_KEYS = {
  all: ['surveys'] as const,
  lists: () => [...SURVEY_KEYS.all, 'list'] as const,
  list: (filters: string) => [...SURVEY_KEYS.lists(), { filters }] as const,
  details: () => [...SURVEY_KEYS.all, 'detail'] as const,
  detail: (id: string) => [...SURVEY_KEYS.details(), id] as const,
}

export function useSurveys() {
  return useQuery({
    queryKey: SURVEY_KEYS.lists(),
    queryFn: () => surveyService.getAllSurveys(),
  })
}

export function useSurvey(id: string) {
  return useQuery({
    queryKey: SURVEY_KEYS.detail(id),
    queryFn: () => surveyService.getSurveyById(id),
    enabled: !!id,
  })
}

export function useCreateSurvey() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (data: CreateSurveyRequest) => surveyService.createSurvey(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.lists() })
    },
  })
}

export function useUpdateSurvey() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ id, survey }: { id: string; survey: UpdateSurveyRequest }) => 
      surveyService.updateSurvey(id, survey),
    onSuccess: (_data: any, variables: any) => {
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.lists() })
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.detail(variables.id) })
    },
  })
}

export function useDeleteSurvey() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (id: string) => surveyService.deleteSurvey(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.lists() })
    },
  })
}

export function usePublishSurvey() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (id: string) => surveyService.publishSurvey(id),
    onSuccess: (_data: any, id: string) => {
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.lists() })
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.detail(id) })
    },
  })
}

export function useArchiveSurvey() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (id: string) => surveyService.archiveSurvey(id),
    onSuccess: (_data: any, id: string) => {
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.lists() })
      queryClient.invalidateQueries({ queryKey: SURVEY_KEYS.detail(id) })
    },
  })
}
