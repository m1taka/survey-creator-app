// Infrastructure Layer - Survey API Client
import { httpClient } from '../http/HttpClient'

export interface SurveyDTO {
  id: string
  title: string
  description: string
  questions: QuestionDTO[]
  status: string
  createdAt: string
  updatedAt: string
}

export interface QuestionDTO {
  id: string
  text: string
  type: string
  options: Array<{ id: string; text: string; value: string }>
  required: boolean
  order: number
}

export interface CreateSurveyRequest {
  title: string
  description: string
  questions: Array<{
    text: string
    type: string
    options: Array<{ id: string; text: string; value: string }>
    required: boolean
    order: number
  }>
}

export interface UpdateSurveyRequest {
  title: string
  description: string
  questions: Array<{
    text: string
    type: string
    options: Array<{ id: string; text: string; value: string }>
    required: boolean
    order: number
  }>
}

export class SurveyApiClient {
  private readonly baseUrl = '/surveys'

  async getAllSurveys(): Promise<SurveyDTO[]> {
    return httpClient.get<SurveyDTO[]>(this.baseUrl)
  }

  async getSurveyById(id: string): Promise<SurveyDTO> {
    return httpClient.get<SurveyDTO>(`${this.baseUrl}/${id}`)
  }

  async createSurvey(survey: CreateSurveyRequest): Promise<SurveyDTO> {
    return httpClient.post<SurveyDTO>(this.baseUrl, survey)
  }

  async updateSurvey(id: string, survey: UpdateSurveyRequest): Promise<SurveyDTO> {
    return httpClient.put<SurveyDTO>(`${this.baseUrl}/${id}`, survey)
  }

  async deleteSurvey(id: string): Promise<void> {
    return httpClient.delete<void>(`${this.baseUrl}/${id}`)
  }

  async publishSurvey(id: string): Promise<SurveyDTO> {
    return httpClient.post<SurveyDTO>(`${this.baseUrl}/${id}/publish`, {})
  }

  async archiveSurvey(id: string): Promise<SurveyDTO> {
    return httpClient.post<SurveyDTO>(`${this.baseUrl}/${id}/archive`, {})
  }
}

export const surveyApiClient = new SurveyApiClient()
