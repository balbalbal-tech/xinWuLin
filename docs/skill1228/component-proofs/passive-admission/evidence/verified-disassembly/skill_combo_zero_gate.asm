
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006c2ae6 <KSkillManager::~KSkillManager()@@Base+0x47ea>:
  6c2ae6:	55                   	push   %rbp
  6c2ae7:	48 89 e5             	mov    %rsp,%rbp
  6c2aea:	53                   	push   %rbx
  6c2aeb:	48 81 ec b8 00 00 00 	sub    $0xb8,%rsp
  6c2af2:	48 89 7d 98          	mov    %rdi,-0x68(%rbp)
  6c2af6:	48 89 75 90          	mov    %rsi,-0x70(%rbp)
  6c2afa:	48 89 55 88          	mov    %rdx,-0x78(%rbp)
  6c2afe:	89 4d 84             	mov    %ecx,-0x7c(%rbp)
  6c2b01:	44 89 45 80          	mov    %r8d,-0x80(%rbp)
  6c2b05:	48 83 7d 90 00       	cmpq   $0x0,-0x70(%rbp)
  6c2b0a:	0f 84 fb 06 00 00    	je     6c320b <KSkillManager::~KSkillManager()@@Base+0x4f0f>
  6c2b10:	48 83 7d 88 00       	cmpq   $0x0,-0x78(%rbp)
  6c2b15:	0f 84 f3 06 00 00    	je     6c320e <KSkillManager::~KSkillManager()@@Base+0x4f12>
  6c2b1b:	48 8b 45 90          	mov    -0x70(%rbp),%rax
  6c2b1f:	8b 80 84 0b 00 00    	mov    0xb84(%rax),%eax
  6c2b25:	85 c0                	test   %eax,%eax
  6c2b27:	0f 84 e4 06 00 00    	je     6c3211 <KSkillManager::~KSkillManager()@@Base+0x4f15>
