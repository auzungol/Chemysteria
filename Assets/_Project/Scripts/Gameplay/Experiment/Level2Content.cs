using System.Collections.Generic;

public sealed class Level2LocalizedEntry
{
    public readonly string Key;
    public readonly string English;
    public readonly string Turkish;

    public Level2LocalizedEntry(string key, string english, string turkish)
    {
        Key = key;
        English = english;
        Turkish = turkish;
    }
}

public sealed class Level2TutorialCard
{
    public readonly string TitleKey;
    public readonly string BodyKey;
    public readonly string ImageKey;

    public Level2TutorialCard(string titleKey, string bodyKey, string imageKey)
    {
        TitleKey = titleKey;
        BodyKey = bodyKey;
        ImageKey = imageKey;
    }
}

public static class Level2Content
{
    public static readonly Level2TutorialCard[] Cards =
    {
        new Level2TutorialCard("level2.tutorial1.title", "level2.tutorial1.body", "level2.tutorial1.image"),
        new Level2TutorialCard("level2.tutorial2.title", "level2.tutorial2.body", "level2.tutorial2.image"),
        new Level2TutorialCard("level2.tutorial3.title", "level2.tutorial3.body", "level2.tutorial3.image")
    };

    public static readonly Level2LocalizedEntry[] Entries =
    {
        E("level2.tutorial.header", "LEVEL 2 · SULFURIC ACID", "2. SEVİYE · SÜLFÜRİK ASİT"),
        E("level2.tutorial.next", "Next", "İleri"),
        E("level2.tutorial1.title", "Meet the reaction", "Tepkimemizle tanış"),
        E("level2.tutorial1.body", "In this virtual model, water and sulfur trioxide (SO₃) form sulfuric acid (H₂SO₄). The reaction releases a great deal of heat.", "Bu sanal modelde su ile kükürt trioksit (SO₃) birleşerek sülfürik asit (H₂SO₄) oluşturur. Tepkimede çok fazla ısı açığa çıkar."),
        E("level2.tutorial1.image", "SO₃ + H₂O → H₂SO₄", "SO₃ + H₂O → H₂SO₄"),
        E("level2.tutorial2.title", "Order matters", "Sıra önemlidir"),
        E("level2.tutorial2.body", "Start with water in the main beaker, then add SO₃ in controlled portions. Never pour water onto SO₃. The model uses about 0.44 mL water per 1 mL liquid SO₃ as a simplified stoichiometric guide.", "Ana beherde önce suyu bulundur, ardından SO₃'ü kontrollü porsiyonlarla ekle. SO₃'ün üzerine su dökme. Model, basitleştirilmiş mol oranı için 1 mL sıvı SO₃ başına yaklaşık 0,44 mL su kullanır."),
        E("level2.tutorial2.image", "Water first · SO₃ slowly", "Önce su · SO₃ yavaşça"),
        E("level2.tutorial3.title", "Watch and wait", "Gözle ve bekle"),
        E("level2.tutorial3.body", "Mixing is strongly exothermic (about −227 kJ per mole in this model). Expect heat and a dense white sulfuric-acid mist. This is a virtual demonstration only; never reproduce it in a real lab.", "Karışım güçlü biçimde ekzotermiktir (bu modelde mol başına yaklaşık −227 kJ). Isı ve yoğun beyaz sülfürik asit sisi bekle. Bu yalnızca sanal bir gösterimdir; gerçek laboratuvarda deneme."),
        E("level2.tutorial3.image", "ΔH ≈ −227 kJ/mol", "ΔH ≈ −227 kJ/mol"),
        E("level2.lab.title", "Sulfuric acid simulation", "Sülfürik asit simülasyonu"),
        E("level2.lab.equation", "SO₃ + H₂O → H₂SO₄ + heat", "SO₃ + H₂O → H₂SO₄ + ısı"),
        E("level2.material.water", "Water · H₂O", "Su · H₂O"),
        E("level2.material.so3", "Sulfur trioxide · SO₃", "Kükürt trioksit · SO₃"),
        E("level2.material.beaker", "Main reaction beaker", "Ana tepkime beheri"),
        E("level2.assistant.button", "Ask the assistant", "Asistana sor"),
        E("level2.hint.0", "Begin with water in the beaker.", "Behere önce su ekle."),
        E("level2.hint.1", "Add SO₃ in small portions and watch the heat.", "SO₃'ü küçük porsiyonlarla ekle ve ısıyı izle."),
        E("level2.hint.2", "Aim for about 0.44 mL water per 1 mL liquid SO₃.", "1 mL sıvı SO₃ başına yaklaşık 0,44 mL su hedefle."),
        E("level2.quantity.title", "Add a material", "Madde ekle"),
        E("level2.quantity.instruction", "Choose the amount for this addition.", "Bu ekleme için miktarı seç."),
        E("level2.quantity.confirm", "Add", "Onayla"),
        E("level2.quantity.cancel", "Cancel", "İptal"),
        E("level2.quantity.unit", "mL", "mL"),
        E("level2.lab.finish", "Finish experiment", "Deneyi bitir"),
        E("level2.lab.elapsed", "TIME", "SÜRE"),
        E("level2.lab.temperature", "TEMP", "SICAKLIK"),
        E("level2.status.ready", "Place water in the beaker first.", "Önce behere su ekle."),
        E("level2.status.water", "Water added. Add SO₃ slowly.", "Su eklendi. SO₃'ü yavaşça ekle."),
        E("level2.status.wait", "Reaction in progress — wait for the clock.", "Tepkime sürüyor — saat bitene kadar bekle."),
        E("level2.status.complete", "Clear, viscous acid remains as the white acid mist dissipates.", "Beyaz asit sisi dağılırken renksiz, kıvamlı asit kalır."),
        E("level2.status.order", "Order error: SO₃ was added before water.", "Sıra hatası: SO₃ sudan önce eklendi."),
        E("level2.status.ratio", "The mixture is outside the target ratio.", "Karışım hedef oranın dışında."),
        E("level2.status.overflow", "The beaker overflowed. The run is marked failed.", "Beher taştı. Deney başarısız olarak işaretlendi."),
        E("level2.result.success", "Reaction completed!", "Tepkime tamamlandı!"),
        E("level2.result.failure", "Experiment failed", "Deney başarısız"),
        E("level2.result.body", "Review your choices and reaction conditions.", "Seçimlerini ve tepkime koşullarını gözden geçir."),
        E("level2.result.short.success", "You followed the sequence and reached the target mixture.", "Sırayı izledin ve hedef karışıma ulaştın."),
        E("level2.result.short.failure", "One or more reaction conditions were missed.", "Tepkime koşullarından biri veya birkaçı sağlanmadı."),
        E("level2.result.score", "SCORE", "PUAN"),
        E("level2.result.time", "TIME", "SÜRE"),
        E("level2.result.stars", "STARS", "YILDIZ"),
        E("level2.result.continue", "Continue", "Devam et"),
        E("level2.result.details", "View details", "Detayları gör"),
        E("level2.details.title", "Experiment feedback", "Deney geri bildirimi"),
        E("level2.details.close", "Close", "Kapat"),
        E("level2.details.order.good", "✓ Correct order: water first, then SO₃.", "✓ Doğru sıra: önce su, sonra SO₃."),
        E("level2.details.order.bad", "✕ Order error: SO₃ was added before water.", "✕ Sıra hatası: SO₃ sudan önce eklendi."),
        E("level2.details.ratio.good", "✓ Molar-volume guide: {0:0.0} mL water for {1:0.0} mL SO₃.", "✓ Mol hacim kılavuzu: {1:0.0} mL SO₃ için {0:0.0} mL su."),
        E("level2.details.ratio.bad", "✕ Target was {0:0.0} mL water; you used {1:0.0} mL.", "✕ Hedef {0:0.0} mL suydu; {1:0.0} mL kullandın."),
        E("level2.details.volume.good", "✓ The total amount stayed within the beaker limit.", "✓ Toplam miktar beher sınırları içinde kaldı."),
        E("level2.details.volume.bad", "✕ The mixture overflowed the beaker limit.", "✕ Karışım beher kapasitesini aştı."),
        E("level2.details.time.good", "✓ Completion time: {0}.", "✓ Tamamlama süresi: {0}."),
        E("level2.details.time.bad", "✕ The experiment exceeded the time target.", "✕ Deney hedef süreyi aştı."),
        E("level2.details.heat", "The reaction released approximately {0:0} kJ in the simulation.", "Simülasyonda tepkime yaklaşık {0:0} kJ enerji açığa çıkardı."),
        E("level2.details.observation", "Observation: colorless, viscous H₂SO₄ remains while dense white acid mist rises.", "Gözlem: yoğun beyaz asit sisi yükselirken renksiz, kıvamlı H₂SO₄ kalır."),
        E("level2.details.safety", "This SO₃ + water demonstration is virtual only. Real contact can react violently and produce corrosive acid mist.", "SO₃ + su gösterimi yalnızca sanaldır. Gerçek temas şiddetli tepkimeye ve aşındırıcı asit sisine yol açabilir.")
    };

    private static Level2LocalizedEntry E(string key, string en, string tr)
    {
        return new Level2LocalizedEntry(key, en, tr);
    }
}
