window.budgetStorage = {
    savePeople: function (people) {
        localStorage.setItem('people', JSON.stringify(people));
    },
    loadPeople: function () {
        return JSON.parse(localStorage.getItem('people') || "[]");
    },
    saveItems: function (items) {
        localStorage.setItem('budgetItems', JSON.stringify(items));
    },
    loadItems: function () {
        return JSON.parse(localStorage.getItem('budgetItems') || "[]");
    }
};
