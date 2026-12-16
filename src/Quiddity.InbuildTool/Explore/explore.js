// Quiddity's own: explores the Index as data (index.json), which the page holds.
(function () {
  "use strict";

  var data = JSON.parse(document.getElementById("quiddity-index").textContent);
  var main = document.getElementById("explore");

  function article(noun) {
    return ("aeiou".indexOf(noun.charAt(0).toLowerCase()) >= 0 ? "an " : "a ") + noun;
  }

  function plural(n, one, many) {
    return n + " " + (n === 1 ? one : many);
  }

  function element(tag, className, text) {
    var e = document.createElement(tag);
    if (className) e.className = className;
    if (text !== undefined && text !== null) e.textContent = text;
    return e;
  }

  // A name, linked to where it was made if the source is there
  function named(text, place) {
    if (place && place.href) {
      var link = element("a", "name", text);
      link.href = place.href;
      return link;
    }
    return element("span", "name", text);
  }

  function where(place) {
    return place ? place.file + ", line " + place.line : "Inform's own";
  }

  // The categories, in the order of the Index's pages, each with what is said of an entry
  var sections = [
    { key: "kinds", title: "Kinds", describe: function (k) {
      return (k.superkind ? "a kind of " + k.superkind : "a kind") + (k.plural ? " (plural " + k.plural + ")" : "");
    } },
    { key: "instances", title: "Instances", describe: function (i) {
      return (i.kind ? article(i.kind) : "an instance") + (i.within ? ", in " + i.within : "");
    } },
    { key: "actions", title: "Actions", describe: function (a) {
      return a.outOfWorld ? "an action out of world" : "an action";
    } },
    { key: "rulebooks", title: "Rulebooks", children: "rules", describe: function (b) {
      return "a rulebook of " + plural(b.rules.length, "rule", "rules");
    }, child: function (r) {
      return { name: r.name || r.preamble || "(a rule)", what: r.name && r.preamble ? r.preamble : "", place: r.place };
    } },
    { key: "rules", title: "Rules", label: function (r) { return r.name || r.preamble || "(a rule)"; }, describe: function (r) {
      return r.name && r.preamble ? r.preamble : "a rule";
    } },
    { key: "phrases", title: "Phrases", describe: function (p) {
      return p.heading || "a phrase";
    } },
    { key: "scenes", title: "Scenes", children: "ends", describe: function (s) {
      return s.ends.length ? "a scene which can end " + s.ends.map(function (e) { return e.name; }).join(", ") : "a scene";
    }, child: function (e) {
      return { name: e.name, what: "a way to end", place: e.place };
    } },
    { key: "tables", title: "Tables", describe: function (t) {
      return plural(t.rows, "row", "rows") + (t.columns.length ? ": " + t.columns.filter(Boolean).join(", ") : "");
    } },
    { key: "variables", title: "Variables", describe: function (v) {
      return v.contents ? "a variable: " + v.contents : "a variable";
    } },
    { key: "properties", title: "Properties", describe: function () { return "a property"; },
      unplaced: "The Index doesn't say where properties are made, so they're listed with what Inform's own extensions make." },
    { key: "relations", title: "Relations", describe: function (r) {
      return r.description ? "a relation, " + r.description : "a relation";
    } },
    { key: "lexicon", title: "Lexicon", describe: function (t) { return article(t.partOfSpeech); } }
  ];

  // What the story itself made: an entry with a place, or holding one which has
  function isOwn(section, item) {
    if (item.place) return true;
    var children = section.children ? item[section.children] || [] : [];
    return children.some(function (c) { return !!c.place; });
  }

  function labelOf(section, item) {
    return section.label ? section.label(item) : item.name;
  }

  // ---- The page

  var header = element("header", "top");
  header.appendChild(element("h1", null, "Explore the Index"));
  var search = element("input", "search");
  search.type = "search";
  search.placeholder = "Search the Index";
  search.setAttribute("aria-label", "Search the Index");
  header.appendChild(search);
  var everything = element("label", "everything");
  var everythingBox = element("input");
  everythingBox.type = "checkbox";
  everything.appendChild(everythingBox);
  everything.appendChild(document.createTextNode(" Include what Inform's own extensions make"));
  header.appendChild(everything);
  main.appendChild(header);

  var layout = element("div", "layout");
  var contents = element("nav", "contents");
  var body = element("div", "sections");
  layout.appendChild(contents);
  layout.appendChild(body);
  main.appendChild(layout);

  var map = data.map && data.map.rooms && data.map.rooms.length ? data.map : null;
  var mapPart = map ? drawMap(map) : null;
  if (mapPart) {
    body.appendChild(mapPart.section);
    var mapLink = element("a", null, "Map");
    mapLink.href = "#map";
    contents.appendChild(mapLink);
  }

  var byKey = {};
  sections.forEach(function (s) { byKey[s.key] = s; });

  // An entry of a category, as a list item, with the text search looks in
  function entry(section, item) {
    var li = element("li", "entry");
    var line = element("div", "line");
    line.appendChild(named(labelOf(section, item), item.place));
    var what = section.describe(item);
    if (what) line.appendChild(element("span", "what", what));
    line.appendChild(element("span", "where", where(item.place)));
    li.appendChild(line);
    var childNames = [];
    if (section.children && (item[section.children] || []).length) {
      var details = element("details");
      details.appendChild(element("summary", null, section.key === "rulebooks" ? "Its rules, in order" : "Its ends"));
      var sub = element(section.key === "rulebooks" ? "ol" : "ul", "children");
      item[section.children].forEach(function (c) {
        var shown = section.child(c);
        childNames.push(shown.name);
        var cl = element("li");
        cl.appendChild(named(shown.name, shown.place));
        if (shown.what) cl.appendChild(element("span", "what", shown.what));
        cl.appendChild(element("span", "where", where(shown.place)));
        sub.appendChild(cl);
      });
      details.appendChild(sub);
      li.appendChild(details);
    }
    return {
      element: li,
      own: isOwn(section, item),
      text: [labelOf(section, item), what].concat(childNames).join(" \u0001 ").toLowerCase()
    };
  }

  // A section of the page, and its link in the contents: its entries are [section, item] pairs
  function part(id, title, options) {
    var section = element("section", "category");
    section.id = id;
    var heading = element("h2", null, title);
    var count = element("span", "count");
    heading.appendChild(count);
    section.appendChild(heading);
    if (options.about) section.appendChild(element("p", "about", options.about));
    var list = element("ul", "entries");
    section.appendChild(list);
    var empty = element("p", "empty", "Nothing here.");
    section.appendChild(empty);
    body.appendChild(section);

    var link = element("a", options.from ? "added" : null, title);
    link.href = "#" + id;
    var linkCount = element("span", "count");
    link.appendChild(linkCount);
    contents.appendChild(link);

    var entries = options.entries.map(function (pair) {
      var e = entry(pair[0], pair[1]);
      list.appendChild(e.element);
      return e;
    });
    return {
      entries: entries, count: count, linkCount: linkCount, empty: empty, link: link,
      unplaced: options.unplaced, everything: !!options.from
    };
  }

  var parts = [];

  // The sections the story's extensions add, each entry one of the data's: all shown, as asked for
  (data.extensions || []).forEach(function (added, a) {
    if (!added.sections.length && !added.problems.length) return;
    contents.appendChild(element("span", "group", added.extension));
    added.sections.forEach(function (s, n) {
      var entries = s.entries.map(function (e) {
        var section = byKey[e.category];
        var item = section && data[e.category] && data[e.category][e.index];
        return item ? [section, item] : null;
      }).filter(Boolean);
      parts.push(part("added-" + a + "-" + n, s.title, { about: s.about, entries: entries, from: added.extension }));
    });
    if (added.problems.length) {
      var note = element("section", "category problems");
      note.appendChild(element("h2", null, "What couldn't be made of " + added.extension + "'s sections"));
      var list = element("ul");
      added.problems.forEach(function (p) { list.appendChild(element("li", null, p)); });
      note.appendChild(list);
      body.appendChild(note);
    }
  });
  if (parts.length) contents.appendChild(element("span", "group", "The Index"));

  sections.filter(function (s) { return Array.isArray(data[s.key]); }).forEach(function (section) {
    parts.push(part(section.key, section.title, {
      entries: data[section.key].map(function (item) { return [section, item]; }),
      unplaced: section.unplaced
    }));
  });

  function update() {
    var words = search.value.toLowerCase().split(/\s+/).filter(Boolean);
    var all = everythingBox.checked;
    parts.forEach(function (part) {
      var shown = 0;
      part.entries.forEach(function (e) {
        var show = (all || e.own || part.everything) && words.every(function (w) { return e.text.indexOf(w) >= 0; });
        e.element.hidden = !show;
        if (show) shown++;
      });
      part.count.textContent = String(shown);
      part.linkCount.textContent = String(shown);
      part.empty.hidden = shown > 0;
      part.empty.textContent = !all && part.unplaced ? part.unplaced : "Nothing here.";
      part.link.classList.toggle("none", shown === 0);
    });
    if (mapPart) mapPart.highlight(words);
  }

  search.addEventListener("input", update);
  everythingBox.addEventListener("change", update);
  update();

  // ---- The map, as the World page lays it out: each level from the top, north up, east right

  function drawMap(map) {
    var svgNS = "http://www.w3.org/2000/svg";
    var cellWidth = 132, cellHeight = 64, gapX = 40, gapY = 36, pad = 16;
    var byName = {};
    map.rooms.forEach(function (r) { byName[r.name] = r; });
    var xs = map.rooms.map(function (r) { return r.x; });
    var ys = map.rooms.map(function (r) { return r.y; });
    var minX = Math.min.apply(null, xs), maxY = Math.max.apply(null, ys);
    var levels = map.rooms.map(function (r) { return r.z; })
      .filter(function (z, i, all) { return all.indexOf(z) === i; })
      .sort(function (a, b) { return b - a; });

    var section = element("section", "category");
    section.id = "map";
    section.appendChild(element("h2", null, "Map"));

    var regions = [];
    map.rooms.forEach(function (r) {
      if (r.region && !regions.some(function (g) { return g.name === r.region; })) regions.push({ name: r.region, color: r.color });
    });
    if (regions.length) {
      var legend = element("p", "legend");
      regions.forEach(function (g) {
        var key = element("span", "region");
        var swatch = element("span", "swatch");
        swatch.style.background = g.color || "";
        key.appendChild(swatch);
        key.appendChild(document.createTextNode(g.name));
        legend.appendChild(key);
      });
      section.appendChild(legend);
    }

    var shapes = [];
    var panel = element("div", "room-details");
    panel.textContent = "Choose a room to see its exits.";

    function centre(r) {
      return {
        x: pad + (r.x - minX) * (cellWidth + gapX) + cellWidth / 2,
        y: pad + (maxY - r.y) * (cellHeight + gapY) + cellHeight / 2
      };
    }

    function svgElement(tag, attributes) {
      var e = document.createElementNS(svgNS, tag);
      Object.keys(attributes).forEach(function (k) { e.setAttribute(k, attributes[k]); });
      return e;
    }

    // A name in lines short enough for a room
    function lines(name) {
      var out = [], current = "";
      name.split(/\s+/).forEach(function (w) {
        if (current && (current + " " + w).length > 16) { out.push(current); current = w; }
        else current = current ? current + " " + w : w;
      });
      if (current) out.push(current);
      if (out.length > 3) out = out.slice(0, 2).concat([out.slice(2).join(" ").slice(0, 15) + "\u2026"]);
      return out;
    }

    function show(room) {
      panel.textContent = "";
      var title = element("h3");
      title.appendChild(named(room.name, room.place));
      panel.appendChild(title);
      var about = [];
      if (room.region) about.push("in " + room.region);
      if (room.start) about.push("where the story begins");
      about.push(where(room.place));
      panel.appendChild(element("p", "what", about.join("; ")));
      if (!room.exits.length) {
        panel.appendChild(element("p", "empty", "No exits."));
        return;
      }
      var list = element("ul", "exits");
      room.exits.forEach(function (e) {
        var li = element("li");
        li.appendChild(element("span", "direction", e.direction));
        li.appendChild(document.createTextNode(" to "));
        if (e.to) {
          var go = element("a", "room-link", e.to);
          go.href = "#map";
          go.addEventListener("click", function (event) {
            event.preventDefault();
            if (byName[e.to]) show(byName[e.to]);
          });
          li.appendChild(go);
          if (e.door) li.appendChild(document.createTextNode(" via " + e.door));
        } else {
          li.appendChild(document.createTextNode(e.door ? e.door + " (a door)" : "nowhere"));
        }
        if (e.place && e.place.href) {
          li.appendChild(document.createTextNode(" "));
          var source = element("a", "where", where(e.place));
          source.href = e.place.href;
          li.appendChild(source);
        }
        list.appendChild(li);
      });
      panel.appendChild(list);
      shapes.forEach(function (s) { s.group.classList.toggle("chosen", s.room === room); });
    }

    levels.forEach(function (z) {
      var rooms = map.rooms.filter(function (r) { return r.z === z; });
      if (levels.length > 1) {
        var offset = z - Math.min.apply(null, levels);
        section.appendChild(element("h3", "level", offset === 0 ? "Lowest level" : "Level " + offset + " up"));
      }
      var width = 0, height = 0;
      rooms.forEach(function (r) {
        var c = centre(r);
        width = Math.max(width, c.x + cellWidth / 2 + pad);
        height = Math.max(height, c.y + cellHeight / 2 + pad);
      });
      var svg = svgElement("svg", { width: width, height: height, viewBox: "0 0 " + width + " " + height, role: "img" });
      svg.setAttribute("aria-label", "Map of " + plural(rooms.length, "room", "rooms"));

      // The ways between rooms on this level, each drawn once, beneath the rooms
      var drawn = {};
      rooms.forEach(function (r) {
        r.exits.forEach(function (e) {
          var to = e.to && byName[e.to];
          if (!to || to.z !== z || to === r) return;
          var key = [r.name, to.name].sort().join("\u0001");
          if (drawn[key]) return;
          drawn[key] = true;
          var a = centre(r), b = centre(to);
          svg.appendChild(svgElement("line", { x1: a.x, y1: a.y, x2: b.x, y2: b.y, "class": e.door ? "way door" : "way" }));
        });
      });

      rooms.forEach(function (r) {
        var c = centre(r);
        var group = svgElement("g", { "class": "room" + (r.start ? " start" : ""), tabindex: "0" });
        var title = svgElement("title", {});
        title.textContent = r.name;
        group.appendChild(title);
        group.appendChild(svgElement("rect", {
          x: c.x - cellWidth / 2, y: c.y - cellHeight / 2, width: cellWidth, height: cellHeight, rx: 6,
          fill: r.color || "#D3D3D3"
        }));
        var names = lines(r.name);
        names.forEach(function (n, i) {
          var t = svgElement("text", { x: c.x, y: c.y + (i - (names.length - 1) / 2) * 14 + 4, "text-anchor": "middle" });
          t.textContent = n;
          group.appendChild(t);
        });
        // Ways up and down, to other levels
        var marks = r.exits.filter(function (e) {
          var to = e.to && byName[e.to];
          return to && to.z !== z;
        }).map(function (e) { return byName[e.to].z > z ? "\u25B2" : "\u25BC"; })
          .filter(function (m, i, all) { return all.indexOf(m) === i; }).join("");
        if (marks) {
          var m = svgElement("text", { x: c.x + cellWidth / 2 - 6, y: c.y - cellHeight / 2 + 13, "text-anchor": "end", "class": "updown" });
          m.textContent = marks;
          group.appendChild(m);
        }
        group.addEventListener("click", function () { show(r); });
        group.addEventListener("keydown", function (event) {
          if (event.key === "Enter" || event.key === " ") { event.preventDefault(); show(r); }
        });
        svg.appendChild(group);
        shapes.push({ room: r, group: group });
      });
      var frame = element("div", "map-frame");
      frame.appendChild(svg);
      section.appendChild(frame);
    });
    section.appendChild(panel);

    return {
      section: section,
      highlight: function (words) {
        shapes.forEach(function (s) {
          var text = (s.room.name + " " + (s.room.region || "")).toLowerCase();
          var match = words.length > 0 && words.every(function (w) { return text.indexOf(w) >= 0; });
          s.group.classList.toggle("found", match);
          s.group.classList.toggle("faded", words.length > 0 && !match);
        });
      }
    };
  }
})();
