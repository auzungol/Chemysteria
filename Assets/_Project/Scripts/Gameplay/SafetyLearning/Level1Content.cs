using System;
using System.Collections.Generic;

public sealed class Level1LocalizedEntry
{
    public readonly string Key;
    public readonly string English;
    public readonly string Turkish;

    public Level1LocalizedEntry(string key, string english, string turkish)
    {
        Key = key;
        English = english;
        Turkish = turkish;
    }
}

public sealed class Level1LessonCard
{
    public readonly string TitleKey;
    public readonly string BodyKey;
    public readonly string IconLabelKey;

    public Level1LessonCard(string titleKey, string bodyKey, string iconLabelKey)
    {
        TitleKey = titleKey;
        BodyKey = bodyKey;
        IconLabelKey = iconLabelKey;
    }
}

public sealed class Level1QuizQuestion
{
    public readonly string QuestionKey;
    public readonly string[] AnswerKeys;
    public readonly string ExplanationKey;
    public readonly int CorrectAnswer;

    public Level1QuizQuestion(string questionKey, string explanationKey, int correctAnswer, params string[] answerKeys)
    {
        QuestionKey = questionKey;
        ExplanationKey = explanationKey;
        CorrectAnswer = correctAnswer;
        AnswerKeys = answerKeys;
    }
}

public static class Level1Content
{
    public static readonly Level1LessonCard[] Cards =
    {
        new Level1LessonCard("level1.welcome.title", "level1.intro", "level1.assistant"),
        new Level1LessonCard("level1.card1.title", "level1.card1.body", "level1.card1.icon"),
        new Level1LessonCard("level1.card2.title", "level1.card2.body", "level1.card2.icon"),
        new Level1LessonCard("level1.card3.title", "level1.card3.body", "level1.card3.icon"),
        new Level1LessonCard("level1.card4.title", "level1.card4.body", "level1.card4.icon"),
        new Level1LessonCard("level1.card5.title", "level1.card5.body", "level1.card5.icon"),
        new Level1LessonCard("level1.card6.title", "level1.card6.body", "level1.card6.icon")
    };

    public static readonly Level1QuizQuestion[] Questions =
    {
        new Level1QuizQuestion("level1.q1.question", "level1.q1.explanation", 1,
            "level1.q1.a0", "level1.q1.a1", "level1.q1.a2", "level1.q1.a3"),
        new Level1QuizQuestion("level1.q2.question", "level1.q2.explanation", 2,
            "level1.q2.a0", "level1.q2.a1", "level1.q2.a2", "level1.q2.a3"),
        new Level1QuizQuestion("level1.q3.question", "level1.q3.explanation", 0,
            "level1.q3.a0", "level1.q3.a1", "level1.q3.a2", "level1.q3.a3"),
        new Level1QuizQuestion("level1.q4.question", "level1.q4.explanation", 3,
            "level1.q4.a0", "level1.q4.a1", "level1.q4.a2", "level1.q4.a3"),
        new Level1QuizQuestion("level1.q5.question", "level1.q5.explanation", 1,
            "level1.q5.a0", "level1.q5.a1", "level1.q5.a2", "level1.q5.a3"),
        new Level1QuizQuestion("level1.q6.question", "level1.q6.explanation", 2,
            "level1.q6.a0", "level1.q6.a1", "level1.q6.a2", "level1.q6.a3"),
        new Level1QuizQuestion("level1.q7.question", "level1.q7.explanation", 0,
            "level1.q7.a0", "level1.q7.a1", "level1.q7.a2", "level1.q7.a3"),
        new Level1QuizQuestion("level1.q8.question", "level1.q8.explanation", 2,
            "level1.q8.a0", "level1.q8.a1", "level1.q8.a2", "level1.q8.a3")
    };

    public static readonly Level1LocalizedEntry[] Entries =
    {
        E("level1.header", "LEVEL 1 · LAB SAFETY", "1. SEVİYE · LABORATUVAR GÜVENLİĞİ"),
        E("level1.intro", "Hi! I’m your lab assistant. Let’s learn how to protect ourselves and work safely before we begin.", "Merhaba! Ben laboratuvar asistanınım. Çalışmaya başlamadan önce kendimizi nasıl koruyacağımızı ve güvenli çalışmayı öğrenelim."),
        E("level1.welcome.title", "Welcome to the lab", "Laboratuvara hoş geldin"),
        E("level1.assistant", "Your assistant", "Asistanın"),
        E("level1.cardIndicator", "CARD {0} / {1}", "KART {0} / {1}"),
        E("level1.next", "Next", "İleri"),
        E("level1.startQuiz", "Start the quiz", "Quize başla"),
        E("level1.quiz.title", "Safety quiz", "Güvenlik quizi"),
        E("level1.quiz.time", "TIME", "SÜRE"),
        E("level1.quiz.questionLabel", "QUESTION", "SORU"),
        E("level1.quiz.questionNumber", "QUESTION {0} / {1}", "SORU {0} / {1}"),
        E("level1.quiz.check", "Choose an answer to continue.", "Devam etmek için bir yanıt seç."),
        E("level1.quiz.nextQuestion", "Next question", "Sonraki soru"),
        E("level1.quiz.correct", "Correct!", "Doğru!"),
        E("level1.quiz.incorrect", "Not quite.", "Tam değil."),
        E("level1.results.title", "Great work!", "Harika iş çıkardın!"),
        E("level1.results.body", "You completed the laboratory safety quiz.", "Laboratuvar güvenliği quizini tamamladın."),
        E("level1.results.score", "SCORE", "PUAN"),
        E("level1.results.time", "QUIZ TIME", "QUIZ SÜRESİ"),
        E("level1.results.stars", "STARS", "YILDIZ"),
        E("level1.results.scoreLabel", "SCORE", "PUAN"),
        E("level1.results.timeLabel", "QUIZ TIME", "QUIZ SÜRESİ"),
        E("level1.results.starsLabel", "STARS", "YILDIZ"),
        E("level1.results.zero", "Review the lesson and try again.", "Dersi gözden geçirip tekrar deneyebilirsin."),
        E("level1.results.one", "A good start! Keep practicing.", "Güzel bir başlangıç! Pratik yapmaya devam et."),
        E("level1.results.two", "Well done! You know the key safety rules.", "Tebrikler! Temel güvenlik kurallarını biliyorsun."),
        E("level1.results.three", "Excellent! You’re ready to work safely.", "Mükemmel! Güvenli çalışmaya hazırsın."),
        E("level1.results.toMap", "Continue", "Devam et"),

        E("level1.card1.title", "Start with RAMP", "RAMP ile başla"),
        E("level1.card1.body", "Recognize hazards, assess the risks, minimize them, and prepare for emergencies. Think through these steps before every lab activity.", "Tehlikeleri tanı, riskleri değerlendir, riskleri azalt ve acil durumlara hazırlan. Her laboratuvar çalışmasından önce bu adımları düşün."),
        E("level1.card1.icon", "RAMP", "RAMP"),
        E("level1.card2.title", "Protect your eyes", "Gözlerini koru"),
        E("level1.card2.body", "Wear chemical-splash goggles when required by the activity. Regular glasses do not provide the same splash protection. Keep goggles on while the lab work is underway.", "Çalışma gerektiriyorsa kimyasal sıçramalara karşı koruyucu gözlük tak. Normal gözlükler aynı sıçrama korumasını sağlamaz. Laboratuvar çalışması sürerken gözlüğünü çıkarma."),
        E("level1.card2.icon", "Goggles", "Koruyucu gözlük"),
        E("level1.card3.title", "Wear suitable protection", "Uygun koruyucu ekipman giy"),
        E("level1.card3.body", "Wear the protective clothing required for the activity. Choose gloves for the specific chemical and task—no glove protects against every chemical. Wear closed-toe shoes, cover your legs, and tie back long hair.", "Çalışma için gereken koruyucu kıyafetleri giy. Eldiveni kullanılan kimyasala ve işe göre seç; her eldiven her kimyasala karşı korumaz. Kapalı ayakkabı giy, bacaklarını örten kıyafet seç ve uzun saçlarını topla."),
        E("level1.card3.icon", "PPE", "Koruyucu ekipman"),
        E("level1.card4.title", "Read before you handle", "Dokunmadan önce oku"),
        E("level1.card4.body", "Read the chemical label and the safety information for the activity. Follow your teacher’s instructions. Never start an experiment that has not been assigned or approved.", "Kimyasal etiketini ve çalışmaya ait güvenlik bilgilerini oku. Öğretmeninin yönergelerini izle. Verilmemiş veya onaylanmamış bir deneye başlama."),
        E("level1.card4.icon", "Label & SDS", "Etiket ve GBF"),
        E("level1.card5.title", "Handle equipment carefully", "Malzemeleri dikkatle kullan"),
        E("level1.card5.body", "Never pipette by mouth. Keep food and drinks out of the lab. If glassware breaks or equipment is damaged, keep clear and tell your teacher—do not pick up broken glass by hand.", "Pipeti ağzınla kullanma. Laboratuvara yiyecek ve içecek sokma. Cam malzeme kırılır veya ekipman zarar görürse uzak durup öğretmenine haber ver; kırık camı elinle toplama."),
        E("level1.card5.icon", "Glassware", "Cam malzeme"),
        E("level1.card6.title", "Know the emergency steps", "Acil durum adımlarını bil"),
        E("level1.card6.body", "Know where the eyewash and safety shower are. Report every spill or injury to your teacher immediately; do not clean a chemical spill unless trained and instructed. For a chemical splash in the eyes, use the eyewash for at least 15 minutes and get help right away.", "Göz yıkama istasyonunun ve güvenlik duşunun yerini bil. Her dökülmeyi veya yaralanmayı hemen öğretmenine bildir; eğitim alıp yönerge verilmedikçe kimyasal dökülmesini temizleme. Göze kimyasal sıçrarsa göz yıkama istasyonunu en az 15 dakika kullan ve hemen yardım çağır."),
        E("level1.card6.icon", "Emergency", "Acil durum"),

        E("level1.q1.question", "Which item gives the best protection against chemical splashes to the eyes?", "Göze kimyasal sıçramasına karşı en iyi korumayı hangisi sağlar?"),
        E("level1.q1.a0", "Regular reading glasses", "Normal numaralı gözlük"),
        E("level1.q1.a1", "Chemical-splash goggles", "Kimyasal sıçrama gözlüğü"),
        E("level1.q1.a2", "Sunglasses", "Güneş gözlüğü"),
        E("level1.q1.a3", "A face mask", "Yüz maskesi"),
        E("level1.q1.explanation", "Use the eye protection specified for the activity; ordinary glasses are not a substitute for splash goggles.", "Çalışma için belirtilen göz koruyucuyu kullan; normal gözlükler sıçrama gözlüğünün yerine geçmez."),

        E("level1.q2.question", "How should you choose laboratory gloves?", "Laboratuvar eldivenini nasıl seçmelisin?"),
        E("level1.q2.a0", "Choose the thickest gloves available", "Bulabildiğin en kalın eldiveni seç"),
        E("level1.q2.a1", "Use the same gloves for every task", "Her işte aynı eldiveni kullan"),
        E("level1.q2.a2", "Choose gloves compatible with the chemical and task", "Kimyasala ve işe uygun eldiven seç"),
        E("level1.q2.a3", "Gloves are never needed", "Eldiven hiçbir zaman gerekmez"),
        E("level1.q2.explanation", "Glove material must be appropriate for the chemical and task. Ask your teacher if you are unsure.", "Eldiven malzemesi kullanılan kimyasala ve işe uygun olmalı. Emin değilsen öğretmenine sor."),

        E("level1.q3.question", "What should you do before using a chemical?", "Bir kimyasalı kullanmadan önce ne yapmalısın?"),
        E("level1.q3.a0", "Read its label and the activity’s safety directions", "Etiketini ve çalışmanın güvenlik yönergelerini oku"),
        E("level1.q3.a1", "Smell it to identify it", "Tanımak için kokla"),
        E("level1.q3.a2", "Mix a small amount with water", "Az miktarını suyla karıştır"),
        E("level1.q3.a3", "Ask a classmate to guess", "Bir arkadaşından tahmin etmesini iste"),
        E("level1.q3.explanation", "Check the label and follow the safety information and teacher’s instructions before handling a chemical.", "Kimyasala dokunmadan önce etiketini kontrol et; güvenlik bilgilerini ve öğretmeninin yönergelerini izle."),

        E("level1.q4.question", "Which action is safe when using a pipette?", "Pipet kullanırken hangi davranış güvenlidir?"),
        E("level1.q4.a0", "Draw liquid by mouth", "Sıvıyı ağzınla çekmek"),
        E("level1.q4.a1", "Use it without checking the instructions", "Yönergeleri kontrol etmeden kullanmak"),
        E("level1.q4.a2", "Point it toward another person", "Başka birine doğru tutmak"),
        E("level1.q4.a3", "Use the approved pipette aid; never pipette by mouth", "Onaylı pipet yardımcısı kullanmak; asla ağızla pipetlememek"),
        E("level1.q4.explanation", "Mouth pipetting is never allowed. Use the appropriate pipette aid and follow the activity directions.", "Ağızla pipetleme kesinlikle yapılmaz. Uygun pipet yardımcısını kullan ve çalışma yönergelerini izle."),

        E("level1.q5.question", "A glass beaker breaks. What should you do?", "Bir cam beher kırıldı. Ne yapmalısın?"),
        E("level1.q5.a0", "Pick up the pieces quickly by hand", "Parçaları hızla elinle topla"),
        E("level1.q5.a1", "Keep clear and tell your teacher", "Uzak dur ve öğretmenine haber ver"),
        E("level1.q5.a2", "Sweep it into a regular bin", "Sıradan bir çöp kutusuna süpür"),
        E("level1.q5.a3", "Hide it so nobody gets in trouble", "Kimse sorun yaşamasın diye sakla"),
        E("level1.q5.explanation", "Report broken glass. Follow your teacher’s procedure and use the designated broken-glass container.", "Kırık camı bildir. Öğretmeninin yönergesini izle ve cam atıkları için ayrılmış kutuyu kullan."),

        E("level1.q6.question", "You notice an unknown chemical spill. What is the safest first step?", "Ne olduğunu bilmediğin bir kimyasal dökülmesi gördün. İlk güvenli adım nedir?"),
        E("level1.q6.a0", "Wipe it with paper towels", "Kağıt havluyla silmek"),
        E("level1.q6.a1", "Pour water over it", "Üzerine su dökmek"),
        E("level1.q6.a2", "Keep others away and alert your teacher", "Diğerlerini uzak tutup öğretmenine haber vermek"),
        E("level1.q6.a3", "Touch it to see what it is", "Ne olduğunu anlamak için dokunmak"),
        E("level1.q6.explanation", "Do not clean an unknown spill yourself. Alert the teacher and follow the lab’s emergency procedure.", "Ne olduğunu bilmediğin bir dökülmeyi kendin temizleme. Öğretmenine haber ver ve laboratuvarın acil durum yönergesini izle."),

        E("level1.q7.question", "A chemical splashes into someone’s eyes. What should happen?", "Birinin gözüne kimyasal sıçradı. Ne yapılmalı?"),
        E("level1.q7.a0", "Use the eyewash and get help immediately", "Göz yıkama istasyonunu kullanıp hemen yardım çağır"),
        E("level1.q7.a1", "Rub the eyes until they feel better", "İyi hissedene kadar gözlerini ovuştur"),
        E("level1.q7.a2", "Wait to see if it goes away", "Geçip geçmediğini görmek için bekle"),
        E("level1.q7.a3", "Cover the eyes with a cloth", "Gözleri bir bezle kapat"),
        E("level1.q7.explanation", "Begin flushing at the eyewash immediately for at least 15 minutes and summon medical help; follow the school’s emergency plan.", "Göz yıkama istasyonunda hemen en az 15 dakika yıkamaya başla ve tıbbi yardım çağır; okulun acil durum planını izle."),

        E("level1.q8.question", "Which behavior is allowed in a chemistry lab?", "Kimya laboratuvarında hangi davranış uygundur?"),
        E("level1.q8.a0", "Eating a snack at the bench", "Tezgâhta atıştırmalık yemek"),
        E("level1.q8.a1", "Trying an unassigned experiment", "Verilmemiş bir deneyi denemek"),
        E("level1.q8.a2", "Following the teacher’s instructions and keeping food out", "Öğretmen yönergelerini izlemek ve yiyecekleri dışarıda tutmak"),
        E("level1.q8.a3", "Smelling a chemical directly", "Bir kimyasalı doğrudan koklamak"),
        E("level1.q8.explanation", "Only perform assigned activities, follow directions, and keep food and drinks out of the laboratory.", "Yalnızca verilen çalışmaları yap, yönergeleri izle ve yiyecek-içecekleri laboratuvarın dışında tut.")
    };

    private static Level1LocalizedEntry E(string key, string english, string turkish)
    {
        return new Level1LocalizedEntry(key, english, turkish);
    }
}
