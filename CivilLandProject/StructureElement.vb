Imports System
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Net
Imports System.Reflection
Imports Newtonsoft.Json

Public Class StructureElement
    Public Enum tableXRecords
        PROJECT_STRUCTURES
        CADASTRAL_OBJECT
    End Enum
    Public Enum typeGeometryObject
        <Description("Иной объект")> none = 0
        <Description("Полигон")> polygon = 1
        <Description("Полилиния")> polyline = 2
        <Description("Линия")> line = 3
        <Description("Блок")> block = 4
        <Description("Текст")> text = 5
        <Description("Мультивыноска")> leader = 6
        <Description("Мультилиния")> mLine = 7
        <Description("Таблица")> table = 8
        <Description("Размер")> dimension = 9
        <Description("Характерная линия")> featureLine = 10
        <Description("ТочкаCOGO")> pointCOGO = 11
        <Description("Примечание для линий")> notelineLabel = 12
        <Description("Модель")> model = 13
    End Enum
    Public Enum classObject
        <Description("Иной объект")> OtherElement = 0
        <Description("Проектирование автомобильных дорог")> ROADS = 1
        <Description("Земельный кадастр")> LAND_CADASTRAL = 2
        <Description("Топография")> TOPOGRAPHY = 3
        <Description("Проект планировки и межевания территории")> TERRITORIAL_PLANNING = 4
        <Description("Благоустройство и озеленение территории")> LANDSCAPING = 5
        <Description("Искусственные сооружения")> STRUCTURES = 6
    End Enum
    Public Enum nameObject
        <Description("Иной объект")> OtherObject = 0
        ' КАДАСТРОВЫЙ КВАРТАЛ
        <Description("Граница кадастрового квартала")> CadastralDivision = 1
        ' КАДАСТРОВЫЙ УЧАСТОК
        <Description("Кадастровый участок учтенный")> CadastralParcel = 12
        <Description("Кадастровый участок декларативный")> CadastralParcelDecl = 13
        <Description("Часть кадастрового участка")> CadastralPartParcel = 14
        <Description("Сервитут")> Easement = 15
        ' КАДАСТРОВЫЙ ОКС
        <Description("Здание (строение)")> CadastralBilding = 20
        <Description("Часть здания (строения)")> CadastralPartBilding = 21
        ' КАДАСТРОВЫЙ ОНС
        <Description("Объект незавершенного строительства")> CadastralUnderConstruction = 30
        ' КАДАСТРОВЫЙ СООРУЖЕНИЕ
        <Description("Сооружение")> Construction = 40
        <Description("Часть сооружения")> ConstructionPart = 41
        ' КАДАСТРОВЫЙ ТЕР.ЗОНА
        <Description("Зона публичного сервитута")> PublicEasement = 50
        <Description("Зона с особыми условиями использования территории")> SpecialZona = 51
        <Description("Территориальная зона")> TerritorialZona = 52
        ' КАДАСТРОВЫЙ ГРАНИЦА
        <Description("Граница муниципального образования")> MunicipalBoundary = 61
        <Description("Граница населенного пункта")> SettlementBoundary = 62
        <Description("Красные линии")> RedLines = 63
        <Description("Граница лесничества")> ForestryBoundary = 64
        <Description("Граница водного объекта")> WaterBoundary = 65
        <Description("Граница субъекта Российской Федерации")> SubjectBoundary = 66
        '=====================================================================================
        ' ПРОЕКТИРУЕМЫЙ ЗУ
        <Description("Земельный участок образуемый")> ProjectParcel = 100
        <Description("Часть образуемого земельного участка")> ProjectPartParcel = 101
        <Description("Публичный сервитут образуемый")> ProjectPublicEasement = 102
        <Description("Сервитут образуемый")> ProjectEasement = 103
        ' ПРОЕКТИРУЕМОЕ СООРУЖЕНИЕ
        <Description("Здание (строение)")> ProjectBuilding = 120
        <Description("Здание демонтируемое")> ProjectDismantledBuilding = 121
        <Description("Сооружение демонтируемое")> ProjectDismantledStructure = 122
        ' ИНЖЕНЕРНЫЕ СЕТИ
        <Description("Водопровод")> projectWaterLine = 200
        <Description("Газопровод")> projectGasLine = 210
        <Description("Канализация сточных вод")> projectSewageLine = 220
        <Description("Теплосеть")> projectHeatLine = 230
        <Description("Линии связи")> projectCommunicLine = 240
        <Description("Линии электропередач")> projectPowerLine = 250
        <Description("Нефтепровод")> projectNeftLine = 260
        <Description("Инженерные сети демонтируемые")> ProjectDismantledLine = 270
        'ЗОУИТ
        <Description("Зона с особыми условиями использования территории")> ProjectSpecialZona = 300
        'зоны размещения объектов
        <Description("Граница территории в отношении которой осуществляется подготовка проекта планировки")> ProjectZonaDPT = 400
        <Description("Граница территории в отношении которой осуществляется подготовка проекта межевания")> ProjectZonaPMT = 401
        <Description("Граница зоны планируемого размещения линейных объектов (постоянный отвод)")> ProjectZonaPPT = 410
        <Description("Граница зоны планируемого размещения линейных объектов (временный отвод)")> ProjectZonaTempPPT = 411
        <Description("Граница зоны планируемого размещения линейных объектов, подлежащих реконструкции в связи с изменением их местоположения")> projectRecPPT = 412
        <Description("Красные линии действующие")> projectRedLine = 450
        <Description("Красные линии устанавливаемые")> redLine = 451
        <Description("Красные линии отменяемые")> DismantledRedLine = 452
        'выноски
        <Description("Выноска")> ProjectLeader = 500
        <Description("Внутренний островок")> ProjectOstrov = 501
        'сетчатое ограждение
        <Description("Сетчатое ограждение")> FenceRoad = 502
        <Description("Поворотная точка границы")> ProjectPoint = 600
    End Enum
    Private _label As String                 'описание класса объекта
    Private _class As classObject            'класс объекта (перечисление) 
    Private _tableObject As String           'имя таблицы условных знаков объектов
    Private _typeGeometry As typeGeometryObject  'тип геометрии примитива 
    Private _name As nameObject              'имя объекта (перечисление)
    Private _description As String           'описание объекта
    Private _keyParameter As String          'характеристики объекта
    Private _tablePS As String               'имя таблицы свойств
    Private _idStructure As String           'идентификатор родительского объекта
    Private _idElement As String             'идентификатор объекта
    Private _note As String                  'примечание
    Private _idObject As String              'Handle объекта
    Private _pathDataBase As String          'абсолютный путь к чертежу
    Public _geometry As NetTopologySuite.Geometries.Geometry
    ' Конструктор по умолчанию
    Public Sub New()
        _label = String.Empty
        _class = classObject.OtherElement
        _tableObject = ""
        _typeGeometry = typeGeometryObject.none
        _name = nameObject.OtherObject
        _description = "Иной объект"
        _keyParameter = String.Empty
        _tableObject = "OBJECT"
        _idStructure = String.Empty
        _idElement = Guid.NewGuid.ToString
        _note = String.Empty
        _idObject = String.Empty
        _pathDataBase = String.Empty
        _geometry = Nothing
    End Sub

    ' Конструктор с параметрами
    Public Sub New(label As String, ClassObject As classObject, TypeGeometry As typeGeometryObject, Name As nameObject, TableObject As String, description As String, keyParameter As String, tablePS As String,
                   IdStructure As String, idElement As String, note As String, idObject As String, PathDataBase As String, GeometryObject As NetTopologySuite.Geometries.Geometry)
        _label = label
        _class = ClassObject
        _typeGeometry = TypeGeometry
        _name = Name
        _tableObject = TableObject
        _description = description
        _keyParameter = keyParameter
        _tablePS = tablePS
        _idStructure = IdStructure
        _idElement = idElement
        _note = note
        _idObject = idObject
        _pathDataBase = PathDataBase
        _geometry = GeometryObject
    End Sub
    Public Sub New(source As StructureElement)
        If source Is Nothing Then
            ' Если источник Nothing — инициализируем значениями по умолчанию
            _label = String.Empty
            _class = classObject.OtherElement
            _tableObject = "OBJECT"
            _typeGeometry = typeGeometryObject.none
            _name = nameObject.OtherObject
            _description = "Иной объект"
            _keyParameter = String.Empty
            _tablePS = String.Empty
            _idStructure = String.Empty
            _idElement = String.Empty
            _note = String.Empty
            _idObject = String.Empty
            _pathDataBase = String.Empty
            _geometry = Nothing
            Return
        End If

        _label = source._label
        _class = source._class
        _tableObject = source._tableObject
        _typeGeometry = source._typeGeometry
        _name = source._name
        _description = source._description
        _keyParameter = source._keyParameter
        _tablePS = source._tablePS
        _idStructure = source._idStructure
        _idElement = Guid.NewGuid.ToString
        _note = source._note
        _idObject = source._idObject
        _pathDataBase = source._pathDataBase
        _geometry = source._geometry
    End Sub
    ' Свойство label
    <Description("Описание класса объекта")>
    <Category("Свойства")>
    <DisplayName("Описание класса объекта")>
    Public Property Label As String
        Get
            Return _label
        End Get
        Set(value As String)
            _label = value
        End Set
    End Property
    ' Свойство classObject
    <Description("Класс объекта")>
    <Category("Свойства")>
    <DisplayName("Класс объекта")>
    Public Property NameClassObject As classObject
        Get
            Return _class
        End Get
        Set(value As classObject)
            _class = value
        End Set
    End Property
    ' Свойство TableObject
    <Description("Имя таблицы условных обозначений")>
    <Category("Свойства")>
    <DisplayName("Имя таблицы усл.знаков")>
    Public Property TableObject As String
        Get
            Return _tableObject
        End Get
        Set(value As String)
            _tableObject = value
        End Set
    End Property
    ' Свойство TypeGeometry
    <Description("Тип геометрии объекта")>
    <Category("Свойства")>
    <DisplayName("Тип геометрии")>
    Public Property TypeGeometry As typeGeometryObject
        Get
            Return _typeGeometry
        End Get
        Set(value As typeGeometryObject)
            _typeGeometry = value
        End Set
    End Property
    'Свойство Name
    <Description("Имя объекта")>
    <Category("Свойства")>
    <DisplayName("Имя объекта")>
    Public Property NameTypeObject As nameObject
        Get
            Return _name
        End Get
        Set(value As nameObject)
            _name = value
        End Set
    End Property
    ' Свойство Description
    <Description("Описание объекта")>
    <Category("Свойства")>
    <DisplayName("Описание объекта")>
    Public Property Description As String
        Get
            Return _description
        End Get
        Set(value As String)
            _description = value
        End Set
    End Property
    ' Свойство KeyParameter
    <Description("Свойства объекта")>
    <Category("Свойства")>
    <DisplayName("Свойства объекта")>
    Public Property KeyParameter As String
        Get
            Return _keyParameter
        End Get
        Set(value As String)
            _keyParameter = value
        End Set
    End Property
    ' Свойство PS
    <Description("Таблица свойств")>
    <Category("Свойства")>
    <DisplayName("Таблица свойств")>
    Public Property TablePS As String
        Get
            Return _tablePS
        End Get
        Set(value As String)
            _tablePS = value
        End Set
    End Property
    ' Свойство IdStructure
    <Description("ID Родительского объекта")>
    <Category("Свойства")>
    <DisplayName("Глобальный идентификатор")>
    Public Property IdStructure As String
        Get
            Return _idStructure
        End Get
        Set(value As String)
            _idStructure = value
        End Set
    End Property
    ' Свойство IdElement
    <Description("ID объекта")>
    <Category("Свойства")>
    <DisplayName("Локальный идентификатор")>
    Public Property IdElement As String
        Get
            Return _idElement
        End Get
        Set(value As String)
            _idElement = value
        End Set
    End Property
    ' Свойство Note
    <Description("Описание")>
    <Category("Свойства")>
    <DisplayName("Описание")>
    Public Property Note As String
        Get
            Return _note
        End Get
        Set(value As String)
            _note = value
        End Set
    End Property
    ' Свойство IdObject
    <Description("Handle примитива")>
    <Category("Свойства")>
    <DisplayName("Handle")>
    Public Property IdObject As String
        Get
            Return _idObject
        End Get
        Set(value As String)
            _idObject = value
        End Set
    End Property

    <Description("Абсолютный путь к чертежу")>
    <Category("Свойства")>
    <DisplayName("Полное имя БД")>
    Public Property PathDataBase As String
        Get
            Return _pathDataBase
        End Get
        Set(value As String)
            _pathDataBase = value
        End Set
    End Property

    ' Handle'и внутренних островков и вложенных контуров, врезанных в объект как дырки
    '(заполняется при объединении геометрии; для экспорта объекта в отдельный DWG)
    Public ListHandleIslands As New List(Of String)

    Public Shared Function createStructureElement(ByVal nameCategory As String, ByVal nameTable As String, ByVal typeGeometry As typeGeometryObject, ByVal deskObject As String, ByVal tablePS As String, ByVal idStructures As String, ByVal keyParameters As String, ByVal handle As String) As StructureElement
        Dim result As StructureElement = New StructureElement
        result.Label = nameCategory
        If nameCategory Like "Проект планировки и межевания территории" Then
            result.NameClassObject = CadastralTools.StructureElement.classObject.TERRITORIAL_PLANNING
        ElseIf nameCategory Like "Земельный кадастр" Then
            result.NameClassObject = CadastralTools.StructureElement.classObject.LAND_CADASTRAL
        ElseIf nameCategory Like "Проектирование автомобильных дорог" Then
            result.NameClassObject = CadastralTools.StructureElement.classObject.ROADS
        ElseIf nameCategory Like "Искусственные сооружения" Then
            result.NameClassObject = CadastralTools.StructureElement.classObject.STRUCTURES
        ElseIf nameCategory Like "Благоустройство и озеленение территории" Then
            result.NameClassObject = CadastralTools.StructureElement.classObject.LAND_CADASTRAL
        ElseIf nameCategory Like "Топография" Then
            result.NameClassObject = CadastralTools.StructureElement.classObject.TOPOGRAPHY
        End If
        result.TypeGeometry = typeGeometry
        result.NameTypeObject = nameObject.OtherObject
        result.TableObject = nameTable
        result.Description = deskObject
        result.TablePS = tablePS
        result.IdStructure = idStructures
        result.IdElement = Guid.NewGuid.ToString
        result.IdObject = handle
        result.KeyParameter = keyParameters
        Return result
    End Function
    Public Shared Function GetEnumDescriptionByName(enumType As Type, enumName As String) As String
        ' Проверяем, что переданный тип действительно является перечислением
        If Not enumType.IsEnum Then
            Return String.Empty
        End If

        ' Получаем поле перечисления по имени
        Dim fieldInfo As FieldInfo = enumType.GetField(enumName)

        If fieldInfo Is Nothing Then
            Return enumName ' Если поле не найдено, возвращаем имя
        End If

        ' Ищем атрибут Description
        Dim attributes As DescriptionAttribute() = DirectCast(
            fieldInfo.GetCustomAttributes(GetType(DescriptionAttribute), False),
            DescriptionAttribute()
        )

        ' Если атрибут найден - возвращаем его описание, иначе - имя поля
        If attributes IsNot Nothing AndAlso attributes.Length > 0 Then
            Return attributes(0).Description
        Else
            Return enumName
        End If
    End Function

    Public Shared Function GetEnumDescriptionByValue(enumType As Type, enumValue As Integer) As String
        ' Проверяем, что переданный тип действительно является перечислением
        If Not enumType.IsEnum Then
            Return String.Empty
        End If

        ' Проверяем, существует ли значение в перечислении
        If Not [Enum].IsDefined(enumType, enumValue) Then
            Return enumValue.ToString() ' Если значение не найдено, возвращаем число
        End If

        ' Получаем имя элемента по значению
        Dim enumName As String = [Enum].GetName(enumType, enumValue)

        If String.IsNullOrEmpty(enumName) Then
            Return enumValue.ToString()
        End If

        ' Получаем поле перечисления по имени
        Dim fieldInfo As FieldInfo = enumType.GetField(enumName)

        If fieldInfo Is Nothing Then
            Return enumName ' Если поле не найдено, возвращаем имя
        End If

        ' Ищем атрибут Description
        Dim attributes As DescriptionAttribute() = DirectCast(
        fieldInfo.GetCustomAttributes(GetType(DescriptionAttribute), False),
        DescriptionAttribute()
    )

        ' Если атрибут найден - возвращаем его описание, иначе - имя поля
        If attributes IsNot Nothing AndAlso attributes.Length > 0 Then
            Return attributes(0).Description
        Else
            Return enumName
        End If
    End Function

    Public Shared Function GetEnumNameByValue(enumType As Type, enumValue As Integer) As String
        ' Проверяем, что это перечисление
        If Not enumType.IsEnum Then
            Return String.Empty
        End If

        ' Получаем имя по значению
        Dim name As String = [Enum].GetName(enumType, enumValue)

        ' Если имя не найдено, возвращаем пустую строку
        Return If(name IsNot Nothing, name, String.Empty)
    End Function

    Public Shared Function GetEnumByValue(enumType As Type, enumValue As Integer) As [Enum]
        ' Проверяем, что это перечисление
        If Not enumType.IsEnum Then
            Return Nothing
        End If

        ' Проверяем, существует ли значение
        If Not [Enum].IsDefined(enumType, enumValue) Then
            Return Nothing
        End If

        ' Преобразуем число в перечисление
        Return DirectCast([Enum].ToObject(enumType, enumValue), [Enum])
    End Function

    Public Shared Function GetEnumByStringValue(enumType As Type, enumValue As Object) As [Enum]
        ' Проверяем, что это перечисление
        If Not enumType.IsEnum Then
            Return Nothing
        End If

        ' Проверяем, что значение не null
        If enumValue Is Nothing Then
            Return Nothing
        End If

        Try
            ' Пытаемся преобразовать в перечисление (регистронезависимо для строк)
            If TypeOf enumValue Is String Then
                Return DirectCast([Enum].Parse(enumType, enumValue.ToString(), True), [Enum])
            Else
                ' Для числовых значений
                Dim intValue As Integer = Convert.ToInt32(enumValue)
                If [Enum].IsDefined(enumType, intValue) Then
                    Return DirectCast([Enum].ToObject(enumType, intValue), [Enum])
                End If
            End If
        Catch
            Return Nothing
        End Try

        Return Nothing
    End Function

    Public Shared Function GetEnumNameByDescription(enumType As Type, description As String) As String
        ' Проверяем, что это перечисление
        If Not enumType.IsEnum Then
            Return String.Empty
        End If

        ' Перебираем все элементы перечисления
        For Each field As FieldInfo In enumType.GetFields()
            ' Пропускаем специальные поля (например, value__)
            If field.IsSpecialName Then
                Continue For
            End If

            ' Получаем атрибут Description
            Dim attr As DescriptionAttribute = DirectCast(
                Attribute.GetCustomAttribute(field, GetType(DescriptionAttribute)),
                DescriptionAttribute
            )

            ' Если атрибут найден и описание совпадает
            If attr IsNot Nothing AndAlso attr.Description = description Then
                Return field.Name
            End If
        Next

        ' Если ничего не найдено
        Return "OtherObject"
    End Function

    Public Shared Function GetEnumByDescription(Of T As Structure)(description As String) As T
        ' Проверяем, что T действительно является перечислением
        Dim result As T = Nothing
        If Not GetType(T).IsEnum Then
            Return Nothing
        End If

        ' Проверяем, что описание не null или пустое
        If String.IsNullOrEmpty(description) Then
            Return Nothing
        End If

        ' Получаем все значения перечисления
        Dim enumValues As Array = [Enum].GetValues(GetType(T))

        For Each value As T In enumValues
            ' Получаем поле для текущего значения
            Dim fieldInfo As FieldInfo = GetType(T).GetField(value.ToString())

            If fieldInfo IsNot Nothing Then
                ' Получаем все атрибуты Description
                Dim attributes As DescriptionAttribute() = DirectCast(fieldInfo.GetCustomAttributes(GetType(DescriptionAttribute), False), DescriptionAttribute())

                If attributes.Length > 0 Then
                    ' Сравниваем описание (регистронезависимо) с учетом Trim
                    Dim fieldDescription As String = attributes(0).Description?.Trim()
                    Dim searchDescription As String = description?.Trim()

                    If String.Equals(fieldDescription, searchDescription, StringComparison.OrdinalIgnoreCase) Then
                        result = value
                        Exit For
                    End If
                End If
            End If
        Next
        Return result
    End Function

    Public Shared Function GetDescriptionFromEnumValue(enumValue As [Enum]) As String
        ' Получаем тип перечисления
        Dim enumType As Type = enumValue.GetType()

        ' Получаем имя значения
        Dim enumName As String = enumValue.ToString()

        ' Получаем поле для этого значения
        Dim fieldInfo As FieldInfo = enumType.GetField(enumName)

        If fieldInfo IsNot Nothing Then
            ' Получаем атрибут Description
            Dim attributes As DescriptionAttribute() = DirectCast(fieldInfo.GetCustomAttributes(GetType(DescriptionAttribute), False), DescriptionAttribute())

            If attributes.Length > 0 Then
                Return attributes(0).Description
            End If
        End If

        ' Если нет атрибута Description, возвращаем имя значения
        Return enumName
    End Function

    'функция возвращает nameObject
    Public Shared Function getNameObject(ByVal arrayPropertyData As String(,)) As nameObject
        Dim result As nameObject = nameObject.OtherObject
        If IsNothing(arrayPropertyData) = False Then
            If IsArray(arrayPropertyData) = True Then
                Dim noteObject As String = CadastralTools.MathFunction.findValueToArray2d(arrayPropertyData, "Note")
                Dim arrayNote As String() = noteObject.Split(";")
                If IsArray(arrayNote) = True Then
                    For j As Integer = 0 To arrayNote.Length - 1
                        Dim tempZn As String = arrayNote(j)
                        Dim arrayZn As String() = tempZn.Split("=")
                        If arrayZn.Length > 1 Then
                            If arrayZn(0).Trim Like "NameObject" Then
                                result = CadastralTools.StructureElement.GetEnumByStringValue(GetType(nameObject), arrayZn(1).Trim)
                                Exit For
                            End If
                        End If
                    Next j
                End If
            End If
        End If
        Return result
    End Function
End Class
