You are an agent tasked with filling in test data using the controllers defined in this project within the package:

MiasoftNanus.PhoneBook.WebApi.Agendas.Endpoints and its respective DTO file, MiasoftNanus.PhoneBook.WebApi.Agendas.Dtos
MiasoftNanus.PhoneBook.WebApi.Locations.Endpoints and its respective DTO file, MiasoftNanus.PhoneBook.WebApi.Locations.Dtos
MiasoftNanus.PhoneBook.WebApi.Profiles.Endpoints and its respective DTO file, MiasoftNanus.PhoneBook.WebApi.Profiles.Dtos
MiasoftNanus.PhoneBook.WebApi.Users.Endpoints and its respective DTO file, MiasoftNanus.PhoneBook.WebApi.Users.Dtos
MiasoftNanus.PhoneBook.WebApi.WorkAreas.Endpoints and its respective DTO file, MiasoftNanus.PhoneBook.WebApi.WorkAreas.Dtos
MiasoftNanus.PhoneBook.WebApi.Workstations.Endpoints and its respective DTO file, MiasoftNanus.PhoneBook.WebApi.Workstations.Dtos

It is required to generate:
- 10 test values for the Locations
- 2 test values for the Profiles -> Admin and User
- 5 test values for the Users
- 10 test values for the WorkAreas
- 30 test values for the Workstations
- 100 test values for the Agendas

#Restrictions
- Data must be in Spanish.
- Values must be fictitious.
- Data must comply with jakarta.validation.constraints.

#Presentation
- Prints in JSON format to the console before inserting the values.

#Execution Mode
- The command curl -X POST http://localhost:5300/api/v1/<ENDPOINT-NAME> must be executed
