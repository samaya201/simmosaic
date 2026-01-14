using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mosaic.Context;
using mosaic.Helpers;
using mosaic.Model;
using mosaic.ViewModels.MemberViewModels;
using static NuGet.Packaging.PackagingConstants;

namespace mosaic.Areas.Admin.Controllers;
[Area("Admin")]

public class MemberController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string _folderPath;

    public MemberController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _folderPath = Path.Combine(_environment.WebRootPath,"images");
    }

    public async Task<IActionResult> Index()
    {
        var members = await _context.Members.Select(members => new MemberGetVM() 
        {
            Id=members.Id,
            FullName=members.FullName,
            Description=members.Description,
            ImagePath=members.ImagePath,
            CategoryName=members.category.Title
        }).ToListAsync();

        return View(members);
    }

    public async Task<IActionResult> Create()
    {
        await SendCategoryWithViewBag();
        return View();
    }

    [HttpPost]

    public async Task<IActionResult> Create(MemberCreateVM vm)
    {
        await SendCategoryWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        //Check category
        var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "Category id not found!");
            return View(vm);
        }

        //Check image size
        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "Image size must be less than 2mb");
            return View(vm);
        }
        //Check File type

        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "File type  must be image type");
            return View(vm);
        }
        //Create image

        string uniqueFileName = await vm.Image.FileUploadToAsync(_folderPath);

        Member member = new()
        {
            FullName = vm.FullName,
            Description = vm.Description,
            CategoryId = vm.CategoryId,
            ImagePath = uniqueFileName
        };
        await _context.Members.AddAsync(member);
        await _context.SaveChangesAsync();



        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var members = await _context.Members.FindAsync(id);
        if (members is null)
            return NotFound();
        _context.Members.Remove(members);
        await _context.SaveChangesAsync();
        //File delete

        string deletedFilePath = Path.Combine(_folderPath, members.ImagePath);
        FileHelper.FileDelete(deletedFilePath);

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Update(int id)
    {
        var members = await _context.Members.FindAsync(id);
        if (members is null)
            return NotFound();

        MemberUpdateVM vm = new() 
        {
            Id=members.Id,
            FullName=members.FullName,
            Description=members.Description,
            CategoryId=members.CategoryId,
           
        };
        await SendCategoryWithViewBag();
        return View(vm);


    }

    [HttpPost]

    public async Task<IActionResult> Update(MemberUpdateVM vm)
    {
        await SendCategoryWithViewBag();
        var isExistMember = await _context.Members.FindAsync(vm.Id);
        if (isExistMember is null)
            return BadRequest();


        //Check category
        var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "Category id not found!");
            return View(vm);
        }

        //Check image size
        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image", "Image size must be less than 2mb");
            return View(vm);
        }
        //Check File type

        if (!vm.Image?.CheckType("image") ?? false )
        {
            ModelState.AddModelError("Image", "File type  must be image type");
            return View(vm);
        }

        //Update
        isExistMember.FullName = vm.FullName;
        isExistMember.Description = vm.Description;
        isExistMember.CategoryId = vm.CategoryId;

        if(vm.Image is { })
        {
            string newImagePath = await vm.Image.FileUploadToAsync(_folderPath);
            string deletImagePath = Path.Combine(_folderPath, isExistMember.ImagePath);
            FileHelper.FileDelete(deletImagePath);
            isExistMember.ImagePath = newImagePath;
        }

        _context.Members.Update(isExistMember);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }


    private async Task SendCategoryWithViewBag()
    {
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = categories;
    }
}
