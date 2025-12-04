// Domain Layer - Survey Entity
export class Survey {
  constructor(
    public readonly id: string,
    public title: string,
    public description: string,
    public questions: Question[],
    public status: SurveyStatus,
    public readonly createdAt: Date,
    public updatedAt: Date
  ) {}

  static create(data: CreateSurveyData): Survey {
    return new Survey(
      crypto.randomUUID(),
      data.title,
      data.description,
      data.questions.map(q => Question.create(q)),
      SurveyStatus.DRAFT,
      new Date(),
      new Date()
    )
  }

  addQuestion(question: Question): void {
    this.questions.push(question)
    this.updatedAt = new Date()
  }

  removeQuestion(questionId: string): void {
    this.questions = this.questions.filter(q => q.id !== questionId)
    this.updatedAt = new Date()
  }

  publish(): void {
    if (this.questions.length === 0) {
      throw new Error('Cannot publish survey without questions')
    }
    this.status = SurveyStatus.PUBLISHED
    this.updatedAt = new Date()
  }

  archive(): void {
    this.status = SurveyStatus.ARCHIVED
    this.updatedAt = new Date()
  }
}

export class Question {
  constructor(
    public readonly id: string,
    public text: string,
    public type: QuestionType,
    public options: QuestionOption[],
    public required: boolean,
    public order: number
  ) {}

  static create(data: CreateQuestionData): Question {
    return new Question(
      crypto.randomUUID(),
      data.text,
      data.type,
      data.options || [],
      data.required ?? false,
      data.order
    )
  }
}

export interface QuestionOption {
  id: string
  text: string
  value: string
}

export enum SurveyStatus {
  DRAFT = 'draft',
  PUBLISHED = 'published',
  ARCHIVED = 'archived'
}

export enum QuestionType {
  TEXT = 'text',
  MULTIPLE_CHOICE = 'multiple_choice',
  CHECKBOX = 'checkbox',
  RATING = 'rating',
  DATE = 'date'
}

export interface CreateSurveyData {
  title: string
  description: string
  questions: CreateQuestionData[]
}

export interface CreateQuestionData {
  text: string
  type: QuestionType
  options?: QuestionOption[]
  required?: boolean
  order: number
}
