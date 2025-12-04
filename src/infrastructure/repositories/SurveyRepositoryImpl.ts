// Infrastructure Layer - Survey Repository Implementation
import type { SurveyRepository } from '@domain/survey/repositories/SurveyRepository'
import { Survey, Question, SurveyStatus, QuestionType } from '@domain/survey/entities/Survey'
import { surveyApiClient, type SurveyDTO } from '../api/SurveyApiClient'

export class SurveyRepositoryImpl implements SurveyRepository {
  async findAll(): Promise<Survey[]> {
    const dtos = await surveyApiClient.getAllSurveys()
    return dtos.map(this.mapDtoToEntity)
  }

  async findById(id: string): Promise<Survey | null> {
    try {
      const dto = await surveyApiClient.getSurveyById(id)
      return this.mapDtoToEntity(dto)
    } catch (error) {
      return null
    }
  }

  async save(survey: Survey): Promise<Survey> {
    const dto = this.mapEntityToDto(survey)
    const savedDto = await surveyApiClient.createSurvey(dto)
    return this.mapDtoToEntity(savedDto)
  }

  async update(id: string, survey: Survey): Promise<Survey> {
    const dto = this.mapEntityToDto(survey)
    const updatedDto = await surveyApiClient.updateSurvey(id, dto)
    return this.mapDtoToEntity(updatedDto)
  }

  async delete(id: string): Promise<void> {
    await surveyApiClient.deleteSurvey(id)
  }

  private mapDtoToEntity(dto: SurveyDTO): Survey {
    return new Survey(
      dto.id,
      dto.title,
      dto.description,
      dto.questions.map(q => new Question(
        q.id,
        q.text,
        q.type as QuestionType,
        q.options,
        q.required,
        q.order
      )),
      dto.status as SurveyStatus,
      new Date(dto.createdAt),
      new Date(dto.updatedAt)
    )
  }

  private mapEntityToDto(survey: Survey): Partial<SurveyDTO> {
    return {
      id: survey.id,
      title: survey.title,
      description: survey.description,
      questions: survey.questions.map(q => ({
        id: q.id,
        text: q.text,
        type: q.type,
        options: q.options,
        required: q.required,
        order: q.order
      })),
      status: survey.status,
      createdAt: survey.createdAt.toISOString(),
      updatedAt: survey.updatedAt.toISOString()
    }
  }
}

export const surveyRepository = new SurveyRepositoryImpl()
