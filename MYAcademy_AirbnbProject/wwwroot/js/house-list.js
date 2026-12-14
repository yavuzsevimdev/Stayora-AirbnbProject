(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {
        var titleInput = document.getElementById("hlSearchTitle");
        var locationInput = document.getElementById("hlSearchLocation");
        var statusSelect = document.getElementById("hlFilterStatus");
        var categorySelect = document.getElementById("hlFilterCategory");
        var clearBtn = document.getElementById("hlClearFilters");
        var resetEmptyBtn = document.getElementById("hlResetFromEmpty");
        var tableWrap = document.querySelector(".house-list-page .hl-table-wrap");
        var filterEmpty = document.getElementById("hlFilterEmpty");
        var visibleCountEl = document.getElementById("hlVisibleCount");
        var rows = Array.prototype.slice.call(document.querySelectorAll("#hlTableBody .hl-row"));

        if (!rows.length) {
            return;
        }

        function normalize(value) {
            return (value || "").toString().trim().toLocaleLowerCase("tr-TR");
        }

        function syncControlStates(hasTitle, hasLocation, hasStatus, hasCategory) {
            if (titleInput) titleInput.classList.toggle("is-set", hasTitle);
            if (locationInput) locationInput.classList.toggle("is-set", hasLocation);
            if (statusSelect) statusSelect.classList.toggle("is-set", hasStatus);
            if (categorySelect) categorySelect.classList.toggle("is-set", hasCategory);

            var anyActive = hasTitle || hasLocation || hasStatus || hasCategory;
            if (clearBtn) {
                clearBtn.hidden = !anyActive;
            }
        }

        function applyFilters() {
            var titleQuery = titleInput ? normalize(titleInput.value) : "";
            var locationQuery = locationInput ? normalize(locationInput.value) : "";
            var statusValue = statusSelect ? statusSelect.value : "all";
            var categoryValue = categorySelect ? categorySelect.value : "all";

            syncControlStates(
                titleQuery.length > 0,
                locationQuery.length > 0,
                statusValue !== "all",
                categoryValue !== "all"
            );

            var visibleCount = 0;

            rows.forEach(function (row) {
                var rowTitle = normalize(row.dataset.title);
                var rowLocation = normalize(row.dataset.location);
                var rowStatus = row.dataset.status || "";
                var rowCategory = normalize(row.dataset.category);

                var matchesTitle = !titleQuery || rowTitle.indexOf(titleQuery) !== -1;
                var matchesLocation = !locationQuery || rowLocation.indexOf(locationQuery) !== -1;
                var matchesStatus = statusValue === "all" || rowStatus === statusValue;
                var matchesCategory = categoryValue === "all" || rowCategory === categoryValue;

                var isMatch = matchesTitle && matchesLocation && matchesStatus && matchesCategory;
                row.hidden = !isMatch;

                if (isMatch) {
                    visibleCount++;
                }
            });

            if (visibleCountEl) {
                visibleCountEl.textContent = visibleCount;
            }

            if (tableWrap && filterEmpty) {
                var noResults = visibleCount === 0;
                tableWrap.hidden = noResults;
                filterEmpty.hidden = !noResults;
            }
        }

        function resetFilters() {
            if (titleInput) titleInput.value = "";
            if (locationInput) locationInput.value = "";
            if (statusSelect) statusSelect.value = "all";
            if (categorySelect) categorySelect.value = "all";
            applyFilters();
        }

        if (titleInput) titleInput.addEventListener("input", applyFilters);
        if (locationInput) locationInput.addEventListener("input", applyFilters);
        if (statusSelect) statusSelect.addEventListener("change", applyFilters);
        if (categorySelect) categorySelect.addEventListener("change", applyFilters);
        if (clearBtn) clearBtn.addEventListener("click", resetFilters);
        if (resetEmptyBtn) resetEmptyBtn.addEventListener("click", resetFilters);
    });
})();
