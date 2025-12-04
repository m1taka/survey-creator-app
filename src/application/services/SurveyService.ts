// Application Layer - Survey Use Cases
import type { SurveyDTO, UpdateSurveyRequest, CreateSurveyRequest } from '@infrastructure/api/SurveyApiClient'
import { surveyApiClient } from '@infrastructure/api/SurveyApiClient'

export class SurveyService {
  async getAllSurveys(): Promise<SurveyDTO[]> {
    return surveyApiClient.getAllSurveys()
  }

  async getSurveyById(id: string): Promise<SurveyDTO | null> {
    try {
      return await surveyApiClient.getSurveyById(id)
    } catch {
      return null
    }
  }

  async createSurvey(data: CreateSurveyRequest): Promise<SurveyDTO> {
    return surveyApiClient.createSurvey(data)
  }

  async updateSurvey(id: string, survey: UpdateSurveyRequest): Promise<SurveyDTO> {
    return surveyApiClient.updateSurvey(id, survey)
  }

  async deleteSurvey(id: string): Promise<void> {
    return surveyApiClient.deleteSurvey(id)
  }

  async publishSurvey(id: string): Promise<SurveyDTO> {
    return surveyApiClient.publishSurvey(id)
  }

  async archiveSurvey(id: string): Promise<SurveyDTO> {
    return surveyApiClient.archiveSurvey(id)
  }
}

export const surveyService = new SurveyService()
