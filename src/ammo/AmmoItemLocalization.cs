namespace NextOpeningVisitors
{
    internal static class AmmoItemLocalization
    {
        internal static string CurrentLocale()
        {
            try { return LocHelper.GetCurrentLocaleCode(); }
            catch { return "en"; }
        }

        internal static string AmmoName(string id, string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            switch (id)
            {
                case "revolver_ammo": return Pick(localeCode, ".45 AFP弹药", ".45 AFP弾薬", ".45-AFP-Munition", "Патроны .45 AFP", "Munitions .45 AFP", "Munición .45 AFP", "Amunicja .45 AFP", "Munição .45 AFP", ".45 AFP 탄약", "Munizioni .45 AFP", ".45 AFP Ammunition");
                case "revolver_ammo_p": return Pick(localeCode, ".45 AFP弹药（穿甲）", ".45 AFP弾薬（装甲貫通）", ".45-AFP-Munition (AP)", "Патроны .45 AFP (ББ)", "Munitions .45 AFP (AP)", "Munición .45 AFP (AP)", "Amunicja .45 AFP (AP)", "Munição .45 AFP (AP)", ".45 AFP 탄약(철갑)", "Munizioni .45 AFP (AP)", ".45 AFP Ammunition (AP)");
                case "revolver_ammo_nl": return Pick(localeCode, ".45 AFP弹药（非致命）", ".45 AFP弾薬（非致死）", ".45-AFP-Munition (nicht tödlich)", "Патроны .45 AFP (нелетальные)", "Munitions .45 AFP (non létales)", "Munición .45 AFP (no letal)", "Amunicja .45 AFP (nieśmiercionośna)", "Munição .45 AFP (não letal)", ".45 AFP 탄약(비치사)", "Munizioni .45 AFP (non letali)", ".45 AFP Ammunition (Non-Lethal)");
                case "shotgun_ammo": return Pick(localeCode, "12号口径弹药", "12ゲージ弾薬", "12-Gauge-Munition", "Патроны 12 калибра", "Munitions calibre 12", "Munición del calibre 12", "Amunicja kalibru 12", "Munição calibre 12", "12게이지 탄약", "Munizioni calibro 12", "12 gauge Ammunition");
                case "shotgun_ammo_p": return Pick(localeCode, "12号口径弹药（穿甲）", "12ゲージ弾薬（装甲貫通）", "12-Gauge-Munition (AP)", "Патроны 12 калибра (ББ)", "Munitions calibre 12 (AP)", "Munición del calibre 12 (AP)", "Amunicja kalibru 12 (AP)", "Munição calibre 12 (AP)", "12게이지 탄약(철갑)", "Munizioni calibro 12 (AP)", "12 gauge Ammunition (AP)");
                case "shotgun_ammo_nl": return Pick(localeCode, "12号口径弹药（非致命）", "12ゲージ弾薬（非致死）", "12-Gauge-Munition (nicht tödlich)", "Патроны 12 калибра (нелетальные)", "Munitions calibre 12 (non létales)", "Munición del calibre 12 (no letal)", "Amunicja kalibru 12 (nieśmiercionośna)", "Munição calibre 12 (não letal)", "12게이지 탄약(비치사)", "Munizioni calibro 12 (non letali)", "12 gauge Ammunition (Non-Lethal)");
                case "small_pistol_ammo": return Pick(localeCode, ".22 SR弹药", ".22 SR弾薬", ".22-SR-Munition", "Патроны .22 SR", "Munitions .22 SR", "Munición .22 SR", "Amunicja .22 SR", "Munição .22 SR", ".22 SR 탄약", "Munizioni .22 SR", ".22 SR Ammunition");
                case "small_pistol_ammo_p": return Pick(localeCode, ".22 SR弹药（穿甲）", ".22 SR弾薬（装甲貫通）", ".22-SR-Munition (AP)", "Патроны .22 SR (ББ)", "Munitions .22 SR (AP)", "Munición .22 SR (AP)", "Amunicja .22 SR (AP)", "Munição .22 SR (AP)", ".22 SR 탄약(철갑)", "Munizioni .22 SR (AP)", ".22 SR Ammunition (AP)");
                case "small_pistol_ammo_nl": return Pick(localeCode, ".22 SR弹药（非致命）", ".22 SR弾薬（非致死）", ".22-SR-Munition (nicht tödlich)", "Патроны .22 SR (нелетальные)", "Munitions .22 SR (non létales)", "Munición .22 SR (no letal)", "Amunicja .22 SR (nieśmiercionośna)", "Munição .22 SR (não letal)", ".22 SR 탄약(비치사)", "Munizioni .22 SR (non letali)", ".22 SR Ammunition (Non-Lethal)");
                case "heavy_pistol_ammo": return Pick(localeCode, "10毫米弹药", "10mm弾薬", "10-mm-Munition", "Патроны 10 мм", "Munitions 10 mm", "Munición de 10 mm", "Amunicja 10 mm", "Munição 10 mm", "10mm 탄약", "Munizioni da 10 mm", "10mm Ammunition");
                case "heavy_pistol_ammo_p": return Pick(localeCode, "10毫米弹药（穿甲）", "10mm弾薬（装甲貫通）", "10-mm-Munition (AP)", "Патроны 10 мм (ББ)", "Munitions 10 mm (AP)", "Munición de 10 mm (AP)", "Amunicja 10 mm (AP)", "Munição 10 mm (AP)", "10mm 탄약(철갑)", "Munizioni da 10 mm (AP)", "10mm Ammunition (AP)");
                case "heavy_pistol_ammo_nl": return Pick(localeCode, "10毫米弹药（非致命）", "10mm弾薬（非致死）", "10-mm-Munition (nicht tödlich)", "Патроны 10 мм (нелетальные)", "Munitions 10 mm (non létales)", "Munición de 10 mm (no letal)", "Amunicja 10 mm (nieśmiercionośna)", "Munição 10 mm (não letal)", "10mm 탄약(비치사)", "Munizioni da 10 mm (non letali)", "10mm Ammunition (Non-Lethal)");
                default: return id;
            }
        }

        internal static string AmmoFlavor(string id, string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            switch (id)
            {
                case "revolver_ammo": return Pick(localeCode, "少量.45 AFP弹药。弹头粗短，近距离仍有可观杀伤力。", "少量の.45 AFP弾薬。弾は短く太いが、至近距離では十分な威力がある。", "Eine Handvoll .45-AFP-Munition. Die kurzen, kräftigen Patronen sind auf kurze Distanz tödlich.", "Небольшая горсть патронов .45 AFP. Короткие толстые пули опасны на ближней дистанции.", "Une poignée de munitions .45 AFP. Les cartouches sont courtes et trapues, mais mortelles à courte portée.", "Un puñado de munición .45 AFP. Los cartuchos son cortos y gruesos, y siguen siendo letales a corta distancia.", "Garść amunicji .45 AFP. Krótkie, krępe pociski wciąż są zabójcze z bliska.", "Um punhado de munição .45 AFP. Os cartuchos são curtos e robustos, e ainda letais a curta distância.", "소량의 .45 AFP 탄약. 탄두가 짧고 굵지만 근거리에서는 충분히 치명적입니다.", "Una manciata di munizioni .45 AFP. I proiettili sono corti e tozzi, ma restano letali a corta distanza.", "A handful of .45 AFP ammunition. The rounds are short and stout, and still deadly at close range.");
                case "revolver_ammo_p": return Pick(localeCode, "少量.45 AFP穿甲弹，能够击穿防弹衣。", "少量の.45 AFP装甲貫通弾。防弾ベストを貫ける。", "Eine Handvoll .45-AFP-Panzerbrechermunition, die Schutzwesten durchschlagen kann.", "Небольшая горсть бронебойных патронов .45 AFP, способных пробивать бронежилет.", "Une poignée de munitions perforantes .45 AFP, capables de traverser un gilet pare-balles.", "Un puñado de munición perforante .45 AFP, capaz de atravesar chalecos antibalas.", "Garść amunicji przeciwpancernej .45 AFP, zdolnej przebić kamizelkę kuloodporną.", "Um punhado de munição perfurante .45 AFP, capaz de atravessar coletes à prova de balas.", "소량의 .45 AFP 철갑탄. 방탄복을 관통할 수 있습니다.", "Una manciata di munizioni perforanti .45 AFP, in grado di attraversare i giubbotti antiproiettile.", "A handful of .45 AFP armor-piercing rounds, able to punch through body armor.");
                case "revolver_ammo_nl": return Pick(localeCode, "少量.45 AFP非致命弹。采用橡胶弹头，旨在使目标失去行动能力。", "少量の.45 AFP非致死弾。ゴム弾で、対象の行動を封じることを目的とする。", "Eine Handvoll nicht tödlicher .45-AFP-Munition. Gummigeschosse, die das Ziel kampfunfähig machen sollen.", "Небольшая горсть нелетальных патронов .45 AFP. Резиновые пули, чтобы лишить цель подвижности.", "Une poignée de munitions non létales .45 AFP. Pointes en caoutchouc, destinées à neutraliser la cible.", "Un puñado de munición no letal .45 AFP. Puntas de goma, pensadas para inmovilizar al objetivo.", "Garść amunicji nieśmiercionośnej .45 AFP. Gumowe pociski, które mają obezwładnić cel.", "Um punhado de munição não letal .45 AFP. Pontas de borracha, feitas para incapacitar o alvo.", "소량의 .45 AFP 비치사 탄. 고무 탄두로 대상을 제압하기 위한 것입니다.", "Una manciata di munizioni non letali .45 AFP. Punte in gomma, pensate per mettere fuori combattimento il bersaglio.", "A handful of .45 AFP non-lethal rounds. Rubber-tipped, intended to incapacitate the target.");
                case "shotgun_ammo": return Pick(localeCode, "少量12号口径弹药。适用于霰弹枪，近距离威力十足。", "少量の12ゲージ弾薬。ショットガン用で、至近距離の威力は大きい。", "Eine Handvoll 12-Gauge-Munition. Für Schrotflinten, auf kurze Distanz verheerend.", "Небольшая горсть патронов 12 калибра. Для дробовика, на ближней дистанции крайне опасны.", "Une poignée de munitions calibre 12. Conçues pour le fusil à pompe, dévastatrices à courte portée.", "Un puñado de munición del calibre 12. Para escopetas, devastadora a corta distancia.", "Garść amunicji kalibru 12. Do strzelby, miażdżąca z bliska.", "Um punhado de munição calibre 12. Feita para espingardas, devastadora a curta distância.", "소량의 12게이지 탄약. 산탄총용이며 근거리에서 위력이 큽니다.", "Una manciata di munizioni calibro 12. Per fucili a pompa, devastanti a corta distanza.", "A handful of 12 gauge ammunition. Made for shotguns, and devastating at close range.");
                case "shotgun_ammo_p": return Pick(localeCode, "少量12号口径穿甲弹，能够击穿防弹衣。", "少量の12ゲージ装甲貫通弾。防弾ベストを貫ける。", "Eine Handvoll panzerbrechender 12-Gauge-Munition, die Schutzwesten durchschlagen kann.", "Небольшая горсть бронебойных патронов 12 калибра, способных пробивать бронежилет.", "Une poignée de munitions perforantes calibre 12, capables de traverser un gilet pare-balles.", "Un puñado de munición perforante del calibre 12, capaz de atravesar chalecos antibalas.", "Garść amunicji przeciwpancernej kalibru 12, zdolnej przebić kamizelkę kuloodporną.", "Um punhado de munição perfurante calibre 12, capaz de atravessar coletes à prova de balas.", "소량의 12게이지 철갑탄. 방탄복을 관통할 수 있습니다.", "Una manciata di munizioni perforanti calibro 12, in grado di attraversare i giubbotti antiproiettile.", "A handful of 12 gauge armor-piercing rounds, able to punch through body armor.");
                case "shotgun_ammo_nl": return Pick(localeCode, "少量12号口径非致命弹。采用橡胶弹头，旨在使目标失去行动能力。", "少量の12ゲージ非致死弾。ゴム弾で、対象の行動を封じることを目的とする。", "Eine Handvoll nicht tödlicher 12-Gauge-Munition. Gummigeschosse, die das Ziel kampfunfähig machen sollen.", "Небольшая горсть нелетальных патронов 12 калибра. Резиновые пули, чтобы лишить цель подвижности.", "Une poignée de munitions non létales calibre 12. Pointes en caoutchouc, destinées à neutraliser la cible.", "Un puñado de munición no letal del calibre 12. Puntas de goma, pensadas para inmovilizar al objetivo.", "Garść amunicji nieśmiercionośnej kalibru 12. Gumowe pociski, które mają obezwładnić cel.", "Um punhado de munição não letal calibre 12. Pontas de borracha, feitas para incapacitar o alvo.", "소량의 12게이지 비치사 탄. 고무 탄두로 대상을 제압하기 위한 것입니다.", "Una manciata di munizioni non letali calibro 12. Punte in gomma, pensate per mettere fuori combattimento il bersaglio.", "A handful of 12 gauge non-lethal rounds. Rubber-tipped, intended to incapacitate the target.");
                default: return string.Empty;
            }
        }

        internal static string ChipName(string id, string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            string format;
            switch (id)
            {
                case "printer_chip_22_ammo": format = Pick(localeCode, "3D打印机芯片（x{0} .22 SR弹药）", "3Dプリンターチップ（x{0} .22 SR弾薬）", "3D-Drucker-Chip (x{0} .22-SR-Munition)", "Чип 3D-принтера (x{0} патроны .22 SR)", "Puce d’imprimante 3D (x{0} munitions .22 SR)", "Chip de impresora 3D (x{0} munición .22 SR)", "Chip drukarki 3D (x{0} amunicja .22 SR)", "Chip de impressora 3D (x{0} munição .22 SR)", "3D 프린터 칩(x{0} .22 SR 탄약)", "Chip stampante 3D (x{0} munizioni .22 SR)", "3D Printer Chip (x{0} .22 SR Ammunition)"); break;
                case "printer_chip_22_ammo_p": format = Pick(localeCode, "3D打印机芯片（x{0} .22 SR弹药（穿甲））", "3Dプリンターチップ（x{0} .22 SR弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} .22-SR-Munition (AP))", "Чип 3D-принтера (x{0} патроны .22 SR (ББ))", "Puce d’imprimante 3D (x{0} munitions .22 SR (AP))", "Chip de impresora 3D (x{0} munición .22 SR (AP))", "Chip drukarki 3D (x{0} amunicja .22 SR (AP))", "Chip de impressora 3D (x{0} munição .22 SR (AP))", "3D 프린터 칩(x{0} .22 SR 탄약(철갑))", "Chip stampante 3D (x{0} munizioni .22 SR (AP))", "3D Printer Chip (x{0} .22 SR Ammunition (AP))"); break;
                case "printer_chip_22_ammo_nl": format = Pick(localeCode, "3D打印机芯片（x{0} .22 SR弹药（非致命））", "3Dプリンターチップ（x{0} .22 SR弾薬（非致死））", "3D-Drucker-Chip (x{0} .22-SR-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны .22 SR (нелетальные))", "Puce d’imprimante 3D (x{0} munitions .22 SR (non létales))", "Chip de impresora 3D (x{0} munición .22 SR (no letal))", "Chip drukarki 3D (x{0} amunicja .22 SR (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição .22 SR (não letal))", "3D 프린터 칩(x{0} .22 SR 탄약(비치사))", "Chip stampante 3D (x{0} munizioni .22 SR (non letali))", "3D Printer Chip (x{0} .22 SR Ammunition (Non-Lethal))"); break;
                case "printer_chip_10_ammo": format = Pick(localeCode, "3D打印机芯片（x{0} 10毫米弹药）", "3Dプリンターチップ（x{0} 10mm弾薬）", "3D-Drucker-Chip (x{0} 10-mm-Munition)", "Чип 3D-принтера (x{0} патроны 10 мм)", "Puce d’imprimante 3D (x{0} munitions 10 mm)", "Chip de impresora 3D (x{0} munición de 10 mm)", "Chip drukarki 3D (x{0} amunicja 10 mm)", "Chip de impressora 3D (x{0} munição 10 mm)", "3D 프린터 칩(x{0} 10mm 탄약)", "Chip stampante 3D (x{0} munizioni da 10 mm)", "3D Printer Chip (x{0} 10mm Ammunition)"); break;
                case "printer_chip_10_ammo_p": format = Pick(localeCode, "3D打印机芯片（x{0} 10毫米弹药（穿甲））", "3Dプリンターチップ（x{0} 10mm弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} 10-mm-Munition (AP))", "Чип 3D-принтера (x{0} патроны 10 мм (ББ))", "Puce d’imprimante 3D (x{0} munitions 10 mm (AP))", "Chip de impresora 3D (x{0} munición de 10 mm (AP))", "Chip drukarki 3D (x{0} amunicja 10 mm (AP))", "Chip de impressora 3D (x{0} munição 10 mm (AP))", "3D 프린터 칩(x{0} 10mm 탄약(철갑))", "Chip stampante 3D (x{0} munizioni da 10 mm (AP))", "3D Printer Chip (x{0} 10mm Ammunition (AP))"); break;
                case "printer_chip_10_ammo_nl": format = Pick(localeCode, "3D打印机芯片（x{0} 10毫米弹药（非致命））", "3Dプリンターチップ（x{0} 10mm弾薬（非致死））", "3D-Drucker-Chip (x{0} 10-mm-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны 10 мм (нелетальные))", "Puce d’imprimante 3D (x{0} munitions 10 mm (non létales))", "Chip de impresora 3D (x{0} munición de 10 mm (no letal))", "Chip drukarki 3D (x{0} amunicja 10 mm (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição 10 mm (não letal))", "3D 프린터 칩(x{0} 10mm 탄약(비치사))", "Chip stampante 3D (x{0} munizioni da 10 mm (non letali))", "3D Printer Chip (x{0} 10mm Ammunition (Non-Lethal))"); break;
                case "printer_chip_45_ammo": format = Pick(localeCode, "3D打印机芯片（x{0} .45 AFP弹药）", "3Dプリンターチップ（x{0} .45 AFP弾薬）", "3D-Drucker-Chip (x{0} .45-AFP-Munition)", "Чип 3D-принтера (x{0} патроны .45 AFP)", "Puce d’imprimante 3D (x{0} munitions .45 AFP)", "Chip de impresora 3D (x{0} munición .45 AFP)", "Chip drukarki 3D (x{0} amunicja .45 AFP)", "Chip de impressora 3D (x{0} munição .45 AFP)", "3D 프린터 칩(x{0} .45 AFP 탄약)", "Chip stampante 3D (x{0} munizioni .45 AFP)", "3D Printer Chip (x{0} .45 AFP Ammunition)"); break;
                case "printer_chip_45_ammo_p": format = Pick(localeCode, "3D打印机芯片（x{0} .45 AFP弹药（穿甲））", "3Dプリンターチップ（x{0} .45 AFP弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} .45-AFP-Munition (AP))", "Чип 3D-принтера (x{0} патроны .45 AFP (ББ))", "Puce d’imprimante 3D (x{0} munitions .45 AFP (AP))", "Chip de impresora 3D (x{0} munición .45 AFP (AP))", "Chip drukarki 3D (x{0} amunicja .45 AFP (AP))", "Chip de impressora 3D (x{0} munição .45 AFP (AP))", "3D 프린터 칩(x{0} .45 AFP 탄약(철갑))", "Chip stampante 3D (x{0} munizioni .45 AFP (AP))", "3D Printer Chip (x{0} .45 AFP Ammunition (AP))"); break;
                case "printer_chip_45_ammo_nl": format = Pick(localeCode, "3D打印机芯片（x{0} .45 AFP弹药（非致命））", "3Dプリンターチップ（x{0} .45 AFP弾薬（非致死））", "3D-Drucker-Chip (x{0} .45-AFP-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны .45 AFP (нелетальные))", "Puce d’imprimante 3D (x{0} munitions .45 AFP (non létales))", "Chip de impresora 3D (x{0} munición .45 AFP (no letal))", "Chip drukarki 3D (x{0} amunicja .45 AFP (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição .45 AFP (não letal))", "3D 프린터 칩(x{0} .45 AFP 탄약(비치사))", "Chip stampante 3D (x{0} munizioni .45 AFP (non letali))", "3D Printer Chip (x{0} .45 AFP Ammunition (Non-Lethal))"); break;
                case "printer_chip_12_ammo": format = Pick(localeCode, "3D打印机芯片（x{0} 12号口径弹药）", "3Dプリンターチップ（x{0} 12ゲージ弾薬）", "3D-Drucker-Chip (x{0} 12-Gauge-Munition)", "Чип 3D-принтера (x{0} патроны 12 калибра)", "Puce d’imprimante 3D (x{0} munitions calibre 12)", "Chip de impresora 3D (x{0} munición del calibre 12)", "Chip drukarki 3D (x{0} amunicja kalibru 12)", "Chip de impressora 3D (x{0} munição calibre 12)", "3D 프린터 칩(x{0} 12게이지 탄약)", "Chip stampante 3D (x{0} munizioni calibro 12)", "3D Printer Chip (x{0} 12 gauge Ammunition)"); break;
                case "printer_chip_12_ammo_p": format = Pick(localeCode, "3D打印机芯片（x{0} 12号口径弹药（穿甲））", "3Dプリンターチップ（x{0} 12ゲージ弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} 12-Gauge-Munition (AP))", "Чип 3D-принтера (x{0} патроны 12 калибра (ББ))", "Puce d’imprimante 3D (x{0} munitions calibre 12 (AP))", "Chip de impresora 3D (x{0} munición del calibre 12 (AP))", "Chip drukarki 3D (x{0} amunicja kalibru 12 (AP))", "Chip de impressora 3D (x{0} munição calibre 12 (AP))", "3D 프린터 칩(x{0} 12게이지 탄약(철갑))", "Chip stampante 3D (x{0} munizioni calibro 12 (AP))", "3D Printer Chip (x{0} 12 gauge Ammunition (AP))"); break;
                case "printer_chip_12_ammo_nl": format = Pick(localeCode, "3D打印机芯片（x{0} 12号口径弹药（非致命））", "3Dプリンターチップ（x{0} 12ゲージ弾薬（非致死））", "3D-Drucker-Chip (x{0} 12-Gauge-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны 12 калибра (нелетальные))", "Puce d’imprimante 3D (x{0} munitions calibre 12 (non létales))", "Chip de impresora 3D (x{0} munición del calibre 12 (no letal))", "Chip drukarki 3D (x{0} amunicja kalibru 12 (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição calibre 12 (não letal))", "3D 프린터 칩(x{0} 12게이지 탄약(비치사))", "Chip stampante 3D (x{0} munizioni calibro 12 (non letali))", "3D Printer Chip (x{0} 12 gauge Ammunition (Non-Lethal))"); break;
                default: return id;
            }
            return string.Format(format, AmmoItemIds.ChipOutputCount);
        }

        internal static string ChipNameFormat(string id, string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            switch (id)
            {
                case "printer_chip_22_ammo": return Pick(localeCode, "3D打印机芯片（x{0} .22 SR弹药）", "3Dプリンターチップ（x{0} .22 SR弾薬）", "3D-Drucker-Chip (x{0} .22-SR-Munition)", "Чип 3D-принтера (x{0} патроны .22 SR)", "Puce d’imprimante 3D (x{0} munitions .22 SR)", "Chip de impresora 3D (x{0} munición .22 SR)", "Chip drukarki 3D (x{0} amunicja .22 SR)", "Chip de impressora 3D (x{0} munição .22 SR)", "3D 프린터 칩(x{0} .22 SR 탄약)", "Chip stampante 3D (x{0} munizioni .22 SR)", "3D Printer Chip (x{0} .22 SR Ammunition)");
                case "printer_chip_22_ammo_p": return Pick(localeCode, "3D打印机芯片（x{0} .22 SR弹药（穿甲））", "3Dプリンターチップ（x{0} .22 SR弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} .22-SR-Munition (AP))", "Чип 3D-принтера (x{0} патроны .22 SR (ББ))", "Puce d’imprimante 3D (x{0} munitions .22 SR (AP))", "Chip de impresora 3D (x{0} munición .22 SR (AP))", "Chip drukarki 3D (x{0} amunicja .22 SR (AP))", "Chip de impressora 3D (x{0} munição .22 SR (AP))", "3D 프린터 칩(x{0} .22 SR 탄약(철갑))", "Chip stampante 3D (x{0} munizioni .22 SR (AP))", "3D Printer Chip (x{0} .22 SR Ammunition (AP))");
                case "printer_chip_22_ammo_nl": return Pick(localeCode, "3D打印机芯片（x{0} .22 SR弹药（非致命））", "3Dプリンターチップ（x{0} .22 SR弾薬（非致死））", "3D-Drucker-Chip (x{0} .22-SR-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны .22 SR (нелетальные))", "Puce d’imprimante 3D (x{0} munitions .22 SR (non létales))", "Chip de impresora 3D (x{0} munición .22 SR (no letal))", "Chip drukarki 3D (x{0} amunicja .22 SR (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição .22 SR (não letal))", "3D 프린터 칩(x{0} .22 SR 탄약(비치사))", "Chip stampante 3D (x{0} munizioni .22 SR (non letali))", "3D Printer Chip (x{0} .22 SR Ammunition (Non-Lethal))");
                case "printer_chip_10_ammo": return Pick(localeCode, "3D打印机芯片（x{0} 10毫米弹药）", "3Dプリンターチップ（x{0} 10mm弾薬）", "3D-Drucker-Chip (x{0} 10-mm-Munition)", "Чип 3D-принтера (x{0} патроны 10 мм)", "Puce d’imprimante 3D (x{0} munitions 10 mm)", "Chip de impresora 3D (x{0} munición de 10 mm)", "Chip drukarki 3D (x{0} amunicja 10 mm)", "Chip de impressora 3D (x{0} munição 10 mm)", "3D 프린터 칩(x{0} 10mm 탄약)", "Chip stampante 3D (x{0} munizioni da 10 mm)", "3D Printer Chip (x{0} 10mm Ammunition)");
                case "printer_chip_10_ammo_p": return Pick(localeCode, "3D打印机芯片（x{0} 10毫米弹药（穿甲））", "3Dプリンターチップ（x{0} 10mm弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} 10-mm-Munition (AP))", "Чип 3D-принтера (x{0} патроны 10 мм (ББ))", "Puce d’imprimante 3D (x{0} munitions 10 mm (AP))", "Chip de impresora 3D (x{0} munición de 10 mm (AP))", "Chip drukarki 3D (x{0} amunicja 10 mm (AP))", "Chip de impressora 3D (x{0} munição 10 mm (AP))", "3D 프린터 칩(x{0} 10mm 탄약(철갑))", "Chip stampante 3D (x{0} munizioni da 10 mm (AP))", "3D Printer Chip (x{0} 10mm Ammunition (AP))");
                case "printer_chip_10_ammo_nl": return Pick(localeCode, "3D打印机芯片（x{0} 10毫米弹药（非致命））", "3Dプリンターチップ（x{0} 10mm弾薬（非致死））", "3D-Drucker-Chip (x{0} 10-mm-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны 10 мм (нелетальные))", "Puce d’imprimante 3D (x{0} munitions 10 mm (non létales))", "Chip de impresora 3D (x{0} munición de 10 mm (no letal))", "Chip drukarki 3D (x{0} amunicja 10 mm (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição 10 mm (não letal))", "3D 프린터 칩(x{0} 10mm 탄약(비치사))", "Chip stampante 3D (x{0} munizioni da 10 mm (non letali))", "3D Printer Chip (x{0} 10mm Ammunition (Non-Lethal))");
                case "printer_chip_45_ammo": return Pick(localeCode, "3D打印机芯片（x{0} .45 AFP弹药）", "3Dプリンターチップ（x{0} .45 AFP弾薬）", "3D-Drucker-Chip (x{0} .45-AFP-Munition)", "Чип 3D-принтера (x{0} патроны .45 AFP)", "Puce d’imprimante 3D (x{0} munitions .45 AFP)", "Chip de impresora 3D (x{0} munición .45 AFP)", "Chip drukarki 3D (x{0} amunicja .45 AFP)", "Chip de impressora 3D (x{0} munição .45 AFP)", "3D 프린터 칩(x{0} .45 AFP 탄약)", "Chip stampante 3D (x{0} munizioni .45 AFP)", "3D Printer Chip (x{0} .45 AFP Ammunition)");
                case "printer_chip_45_ammo_p": return Pick(localeCode, "3D打印机芯片（x{0} .45 AFP弹药（穿甲））", "3Dプリンターチップ（x{0} .45 AFP弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} .45-AFP-Munition (AP))", "Чип 3D-принтера (x{0} патроны .45 AFP (ББ))", "Puce d’imprimante 3D (x{0} munitions .45 AFP (AP))", "Chip de impresora 3D (x{0} munición .45 AFP (AP))", "Chip drukarki 3D (x{0} amunicja .45 AFP (AP))", "Chip de impressora 3D (x{0} munição .45 AFP (AP))", "3D 프린터 칩(x{0} .45 AFP 탄약(철갑))", "Chip stampante 3D (x{0} munizioni .45 AFP (AP))", "3D Printer Chip (x{0} .45 AFP Ammunition (AP))");
                case "printer_chip_45_ammo_nl": return Pick(localeCode, "3D打印机芯片（x{0} .45 AFP弹药（非致命））", "3Dプリンターチップ（x{0} .45 AFP弾薬（非致死））", "3D-Drucker-Chip (x{0} .45-AFP-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны .45 AFP (нелетальные))", "Puce d’imprimante 3D (x{0} munitions .45 AFP (non létales))", "Chip de impresora 3D (x{0} munición .45 AFP (no letal))", "Chip drukarki 3D (x{0} amunicja .45 AFP (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição .45 AFP (não letal))", "3D 프린터 칩(x{0} .45 AFP 탄약(비치사))", "Chip stampante 3D (x{0} munizioni .45 AFP (non letali))", "3D Printer Chip (x{0} .45 AFP Ammunition (Non-Lethal))");
                case "printer_chip_12_ammo": return Pick(localeCode, "3D打印机芯片（x{0} 12号口径弹药）", "3Dプリンターチップ（x{0} 12ゲージ弾薬）", "3D-Drucker-Chip (x{0} 12-Gauge-Munition)", "Чип 3D-принтера (x{0} патроны 12 калибра)", "Puce d’imprimante 3D (x{0} munitions calibre 12)", "Chip de impresora 3D (x{0} munición del calibre 12)", "Chip drukarki 3D (x{0} amunicja kalibru 12)", "Chip de impressora 3D (x{0} munição calibre 12)", "3D 프린터 칩(x{0} 12게이지 탄약)", "Chip stampante 3D (x{0} munizioni calibro 12)", "3D Printer Chip (x{0} 12 gauge Ammunition)");
                case "printer_chip_12_ammo_p": return Pick(localeCode, "3D打印机芯片（x{0} 12号口径弹药（穿甲））", "3Dプリンターチップ（x{0} 12ゲージ弾薬（装甲貫通））", "3D-Drucker-Chip (x{0} 12-Gauge-Munition (AP))", "Чип 3D-принтера (x{0} патроны 12 калибра (ББ))", "Puce d’imprimante 3D (x{0} munitions calibre 12 (AP))", "Chip de impresora 3D (x{0} munición del calibre 12 (AP))", "Chip drukarki 3D (x{0} amunicja kalibru 12 (AP))", "Chip de impressora 3D (x{0} munição calibre 12 (AP))", "3D 프린터 칩(x{0} 12게이지 탄약(철갑))", "Chip stampante 3D (x{0} munizioni calibro 12 (AP))", "3D Printer Chip (x{0} 12 gauge Ammunition (AP))");
                case "printer_chip_12_ammo_nl": return Pick(localeCode, "3D打印机芯片（x{0} 12号口径弹药（非致命））", "3Dプリンターチップ（x{0} 12ゲージ弾薬（非致死））", "3D-Drucker-Chip (x{0} 12-Gauge-Munition (nicht tödlich))", "Чип 3D-принтера (x{0} патроны 12 калибра (нелетальные))", "Puce d’imprimante 3D (x{0} munitions calibre 12 (non létales))", "Chip de impresora 3D (x{0} munición del calibre 12 (no letal))", "Chip drukarki 3D (x{0} amunicja kalibru 12 (nieśmiercionośna))", "Chip de impressora 3D (x{0} munição calibre 12 (não letal))", "3D 프린터 칩(x{0} 12게이지 탄약(비치사))", "Chip stampante 3D (x{0} munizioni calibro 12 (non letali))", "3D Printer Chip (x{0} 12 gauge Ammunition (Non-Lethal))");
                default: return id;
            }
        }

        internal static string ChipDescription(string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            return Pick(localeCode, "一枚存有3D打印蓝图的芯片。", "3Dプリントの設計図が記録されたチップ。", "Ein Chip mit einem 3D-Druck-Bauplan.", "Чип с чертежом для 3D-печати.", "Une puce contenant un plan d’impression 3D.", "Un chip que contiene un plano de impresión 3D.", "Chip z projektem do druku 3D.", "Um chip com um projeto de impressão 3D.", "3D 프린트 설계도가 담긴 칩입니다.", "Un chip che contiene un progetto di stampa 3D.", "A chip containing a 3D printing blueprint.");
        }

        internal static string GunpowderName(string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            return Pick(localeCode, "火药", "火薬", "Schwarzpulver", "Порох", "Poudre à canon", "Pólvora", "Proch", "Pólvora", "화약", "Polvere da sparo", "Gunpowder");
        }

        internal static string GunpowderFlavor(string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            return Pick(localeCode, "开口金属罐装着的黑色火药，用于装填或打印弹药。", "開口した金属缶に入った黒い火薬。弾薬の装填やプリントに使う。", "Eine geöffnete Metalldose mit Schwarzpulver, zum Laden oder Drucken von Munition.", "Открытая металлическая банка с чёрным порохом для снаряжения или печати боеприпасов.", "Une boîte métallique ouverte de poudre noire, pour charger ou imprimer des munitions.", "Una lata de metal abierta con pólvora negra, para cargar o imprimir munición.", "Otwarta metalowa puszka czarnego prochu do ładowania lub drukowania amunicji.", "Uma lata de metal aberta com pólvora negra, usada para carregar ou imprimir munição.", "검은 화약이 담긴 열린 금속 통. 탄약 장전이나 출력에 쓰입니다.", "Una latta di metallo aperta con polvere nera, usata per caricare o stampare munizioni.", "A dark metal tin of black powder, used to load or print ammunition.");
        }

        internal static string AmmoCaseName(string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            return Pick(localeCode, "弹药盒", "弾薬ケース", "Munitionskasten", "Ящик для патронов", "Caisse à munitions", "Caja de munición", "Skrzynka na amunicję", "Caixa de munição", "탄약 상자", "Cassa per munizioni", "Ammo Case");
        }

        internal static string AmmoCaseFlavor(string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            return Pick(localeCode, "一只用来存放弹药的金属盒。", "弾薬を入れる金属製のケース。", "Ein Metallkasten zur Aufbewahrung von Munition.", "Металлический ящик для хранения боеприпасов.", "Un coffret métallique pour ranger des munitions.", "Una caja de metal para guardar munición.", "Metalowa skrzynka do przechowywania amunicji.", "Uma caixa de metal para guardar munição.", "탄약을 담는 금속 상자입니다.", "Un contenitore di metallo per munizioni.", "A metal case that holds ammunition.");
        }


        internal static string AmmoCaseRecipeTitle(string ammoName, string? localeCode = null)
        {
            localeCode ??= CurrentLocale();
            string format = Pick(localeCode,
                "弹药盒（{0}）",
                "弾薬ケース（{0}）",
                "Munitionskasten ({0})",
                "Ящик для патронов ({0})",
                "Caisse à munitions ({0})",
                "Caja de munición ({0})",
                "Skrzynka na amunicję ({0})",
                "Caixa de munição ({0})",
                "탄약 상자({0})",
                "Cassa per munizioni ({0})",
                "Ammo Case ({0})");
            return string.Format(format, ammoName ?? "");
        }

        // Printer list / selected-recipe labels. The generic ammo_case item name
        // stays unchanged; only these chip recipe titles name the cartridge.
        internal static string PrinterRecipeTitle(
            string chipKey,
            string? targetItemId,
            string? targetDisplayName,
            string? ammoDisplayName,
            string? chipItemName,
            string? localeCode = null)
        {
            string ammo = (ammoDisplayName ?? string.Empty).Trim();
            if (AmmoItemIds.UsesQualifiedAmmoCaseTitle(chipKey, targetItemId) && ammo.Length > 0)
            {
                string title = AmmoCaseRecipeTitle(ammo, localeCode);
                if (!string.IsNullOrWhiteSpace(title))
                    return title;
            }
            if (!string.IsNullOrWhiteSpace(targetDisplayName))
                return targetDisplayName!;
            if (!string.IsNullOrWhiteSpace(chipItemName))
                return chipItemName!;
            return chipKey ?? string.Empty;
        }

        internal static string Pick(string? localeCode, string zh, string ja, string de, string ru, string fr, string es, string pl, string ptBR, string ko, string it, string en)
        {
            switch (ModLocalization.NormalizeLocale(localeCode))
            {
                case "zh": return zh;
                case "ja": return ja;
                case "de": return de;
                case "ru": return ru;
                case "fr": return fr;
                case "es": return es;
                case "pl": return pl;
                case "ptBR": return ptBR;
                case "ko": return ko;
                case "it": return it;
                default: return en;
            }
        }

    }
}
