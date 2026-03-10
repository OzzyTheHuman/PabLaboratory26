using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using Infrastructure.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit; // Pamiętaj o tym usingu!

public class MemoryGenericRepositoryTest
{
    private readonly IGenericRepositoryAsync<Person> _repo = new MemoryGenericRepository<Person>();

    [Fact]
    public async Task AddAsync_ShouldAddPerson_WhenPersonIsValid()
    {
        // Arrange
        var expectedId = Guid.NewGuid();
        var expected = new Person()
        {
            Id = expectedId,       
            FirstName = "Adam"     
        };

        // Act
        await _repo.AddAsync(expected);

        // Assert
        var actual = await _repo.FindByIdAsync(expectedId); 
        
        Assert.NotNull(actual);
        Assert.Equal(expected.FirstName, actual.FirstName);
        Assert.Equal(expected.Id, actual.Id);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenIdAlreadyExists()
    {
        // Arrange
        var person = new Person
        {
            Id = Guid.NewGuid(), 
            FirstName = "Adam"
        };
        await _repo.AddAsync(person);

        var duplicatePerson = new Person
        {
            Id = person.Id, 
            FirstName = "Ewa"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _repo.AddAsync(duplicatePerson));
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenEntityDoesNotExist()
    {
        // Act
        var result = await _repo.FindByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnAllEntities()
    {
        // Arrange
        await _repo.AddAsync(new Person
        {
            Id = Guid.NewGuid(), 
            FirstName = "Adam"
        });
        await _repo.AddAsync(new Person
        {
            Id = Guid.NewGuid(), 
            FirstName = "Ewa"
        });
        await _repo.AddAsync(new Person
        {
            Id = Guid.NewGuid(), 
            FirstName = "Jan"
        });

        // Act
        var results = await _repo.FindAllAsync();

        // Assert
        Assert.NotNull(results);
        Assert.Equal(3, results.Count());
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateExistingEntity()
    {
        // Arrange
        var personId = Guid.NewGuid();
        var person = new Person
        {
            Id = personId, 
            FirstName = "Adam"
        };
        await _repo.AddAsync(person);

        // Act - zmieniamy imię na Ewa i aktualizujemy
        person.FirstName = "Ewa";
        await _repo.UpdateAsync(person);

        // Assert
        var updatedPerson = await _repo.FindByIdAsync(personId);
        Assert.NotNull(updatedPerson);
        Assert.Equal("Ewa", updatedPerson.FirstName);
    }

    [Fact]
    public async Task RemoveByIdAsync_ShouldRemoveEntity_WhenItExists()
    {
        // Arrange
        var personId = Guid.NewGuid();
        await _repo.AddAsync(new Person
        {
            Id = personId, 
            FirstName = "Adam"
        });

        // Act
        await _repo.RemoveByIdAsync(personId);

        // Assert
        var checkPerson = await _repo.FindByIdAsync(personId);
        Assert.Null(checkPerson);
    }

    [Fact]
    public async Task FindPagedAsync_ShouldReturnCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            await _repo.AddAsync(new Person
            {
                Id = Guid.NewGuid(), 
                FirstName = $"Osoba {i}"
            });
        }

        // Act
        var result = await _repo.FindPagedAsync(page: 2, pageSize: 2);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        
        Assert.Contains(result.Items, p => p.FirstName == "Osoba 3"); 
        Assert.Contains(result.Items, p => p.FirstName == "Osoba 4");
    }
}