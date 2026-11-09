  5ca5fe:	c7 85 a0 fd ff ff 00 	mov    DWORD PTR [rbp-0x260],0x0
  5ca605:	00 00 00
  5ca608:	c7 85 a4 fd ff ff 00 	mov    DWORD PTR [rbp-0x25c],0x0
  5ca60f:	00 00 00
  5ca612:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca619:	74 40                	je     5ca65b
  5ca61b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca622:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca628:	be e2 00 00 00       	mov    esi,0xe2
  5ca62d:	48 89 c7             	mov    rdi,rax
  5ca630:	e8 05 a2 f0 ff       	call   4d483a
  5ca635:	89 85 a0 fd ff ff    	mov    DWORD PTR [rbp-0x260],eax
  5ca63b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca642:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca648:	be 90 00 00 00       	mov    esi,0x90
  5ca64d:	48 89 c7             	mov    rdi,rax
  5ca650:	e8 e5 a1 f0 ff       	call   4d483a
  5ca655:	89 85 a4 fd ff ff    	mov    DWORD PTR [rbp-0x25c],eax
  5ca65b:	83 bd a0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x260],0x0
  5ca662:	75 0d                	jne    5ca671
  5ca664:	83 bd a4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x25c],0x0
  5ca66b:	0f 84 75 01 00 00    	je     5ca7e6
  5ca671:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca678:	48 89 c7             	mov    rdi,rax
  5ca67b:	e8 14 55 03 00       	call   5ffb94
  5ca680:	48 89 85 30 fe ff ff 	mov    QWORD PTR [rbp-0x1d0],rax
  5ca687:	48 83 bd 30 fe ff ff 	cmp    QWORD PTR [rbp-0x1d0],0x0
  5ca68e:	00
  5ca68f:	0f 84 51 01 00 00    	je     5ca7e6
  5ca695:	48 8b 85 30 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1d0]
  5ca69c:	48 05 a8 03 00 00    	add    rax,0x3a8
  5ca6a2:	be 02 00 00 00       	mov    esi,0x2
  5ca6a7:	48 89 c7             	mov    rdi,rax
  5ca6aa:	e8 cd f2 19 00       	call   76997c
  5ca6af:	89 85 3c fe ff ff    	mov    DWORD PTR [rbp-0x1c4],eax
  5ca6b5:	83 bd 3c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1c4],0x0
  5ca6bc:	0f 8e 24 01 00 00    	jle    5ca7e6
  5ca6c2:	48 8b 05 ff 3d 8c 01 	mov    rax,QWORD PTR [rip+0x18c3dff]        # 1e8e4c8
  5ca6c9:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5ca6d0:	8b 95 3c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1c4]
  5ca6d6:	89 d6                	mov    esi,edx
  5ca6d8:	48 89 c7             	mov    rdi,rax
  5ca6db:	e8 a0 97 f2 ff       	call   4f3e80
  5ca6e0:	48 89 85 40 fe ff ff 	mov    QWORD PTR [rbp-0x1c0],rax
  5ca6e7:	48 83 bd 40 fe ff ff 	cmp    QWORD PTR [rbp-0x1c0],0x0
  5ca6ee:	00
  5ca6ef:	0f 84 f1 00 00 00    	je     5ca7e6
  5ca6f5:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5ca6fc:	48 89 c7             	mov    rdi,rax
  5ca6ff:	e8 82 28 18 00       	call   74cf86
  5ca704:	83 f8 01             	cmp    eax,0x1
  5ca707:	0f 94 c0             	sete   al
  5ca70a:	84 c0                	test   al,al
  5ca70c:	74 32                	je     5ca740
  5ca70e:	8b 85 a0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x260]
  5ca714:	48 98                	cdqe
  5ca716:	48 01 85 90 fd ff ff 	add    QWORD PTR [rbp-0x270],rax
  5ca71d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca724:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca72a:	be e1 00 00 00       	mov    esi,0xe1
  5ca72f:	48 89 c7             	mov    rdi,rax
  5ca732:	e8 03 a1 f0 ff       	call   4d483a
  5ca737:	48 98                	cdqe
  5ca739:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5ca740:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca747:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca74d:	be 33 00 00 00       	mov    esi,0x33
  5ca752:	48 89 c7             	mov    rdi,rax
  5ca755:	e8 e0 a0 f0 ff       	call   4d483a
  5ca75a:	89 85 48 fe ff ff    	mov    DWORD PTR [rbp-0x1b8],eax
  5ca760:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5ca767:	48 89 c7             	mov    rdi,rax
  5ca76a:	e8 17 28 18 00       	call   74cf86
  5ca76f:	8b 95 48 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1b8]
  5ca775:	89 d3                	mov    ebx,edx
  5ca777:	89 c1                	mov    ecx,eax
  5ca779:	d3 fb                	sar    ebx,cl
  5ca77b:	89 d8                	mov    eax,ebx
  5ca77d:	83 e0 01             	and    eax,0x1
  5ca780:	84 c0                	test   al,al
  5ca782:	74 62                	je     5ca7e6
  5ca784:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca78b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca791:	be 91 00 00 00       	mov    esi,0x91
  5ca796:	48 89 c7             	mov    rdi,rax
  5ca799:	e8 9c a0 f0 ff       	call   4d483a
  5ca79e:	89 85 4c fe ff ff    	mov    DWORD PTR [rbp-0x1b4],eax
  5ca7a4:	83 bd 4c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1b4],0x0
  5ca7ab:	75 0a                	jne    5ca7b7
  5ca7ad:	c7 85 4c fe ff ff 64 	mov    DWORD PTR [rbp-0x1b4],0x64
  5ca7b4:	00 00 00
  5ca7b7:	8b 85 a4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x25c]
  5ca7bd:	89 c1                	mov    ecx,eax
  5ca7bf:	0f af 8d 4c fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1b4]
  5ca7c6:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5ca7cb:	89 c8                	mov    eax,ecx
  5ca7cd:	f7 ea                	imul   edx
  5ca7cf:	c1 fa 05             	sar    edx,0x5
  5ca7d2:	89 c8                	mov    eax,ecx
  5ca7d4:	c1 f8 1f             	sar    eax,0x1f
  5ca7d7:	89 d1                	mov    ecx,edx
  5ca7d9:	29 c1                	sub    ecx,eax
  5ca7db:	89 c8                	mov    eax,ecx
  5ca7dd:	48 98                	cdqe
  5ca7df:	48 01 85 90 fd ff ff 	add    QWORD PTR [rbp-0x270],rax
  5ca7e6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca7ed:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca7f3:	be df 00 00 00       	mov    esi,0xdf
  5ca7f8:	48 89 c7             	mov    rdi,rax
  5ca7fb:	e8 3a a0 f0 ff       	call   4d483a
  5ca800:	89 c3                	mov    ebx,eax
  5ca802:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca809:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca80f:	be e0 00 00 00       	mov    esi,0xe0
  5ca814:	48 89 c7             	mov    rdi,rax
  5ca817:	e8 1e a0 f0 ff       	call   4d483a
  5ca81c:	89 da                	mov    edx,ebx
  5ca81e:	29 c2                	sub    edx,eax
  5ca820:	89 d0                	mov    eax,edx
  5ca822:	89 85 a8 fd ff ff    	mov    DWORD PTR [rbp-0x258],eax
  5ca828:	b8 00 00 00 00       	mov    eax,0x0
  5ca82d:	83 bd a8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x258],0x0
  5ca834:	0f 49 85 a8 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x258]
  5ca83b:	89 85 a8 fd ff ff    	mov    DWORD PTR [rbp-0x258],eax
  5ca841:	8b 85 a8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x258]
  5ca847:	89 c7                	mov    edi,eax
  5ca849:	e8 b2 a1 f0 ff       	call   4d4a00
  5ca84e:	85 c0                	test   eax,eax
  5ca850:	0f 95 c0             	setne  al
  5ca853:	84 c0                	test   al,al
  5ca855:	74 1c                	je     5ca873
  5ca857:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5ca85e:	48 89 c2             	mov    rdx,rax
  5ca861:	48 c1 ea 3f          	shr    rdx,0x3f
  5ca865:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ca869:	48 d1 f8             	sar    rax,1
  5ca86c:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca873:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca87a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca880:	be 8b 01 00 00       	mov    esi,0x18b
  5ca885:	48 89 c7             	mov    rdi,rax
  5ca888:	e8 ad 9f f0 ff       	call   4d483a
  5ca88d:	89 c7                	mov    edi,eax
  5ca88f:	e8 6c a1 f0 ff       	call   4d4a00
  5ca894:	85 c0                	test   eax,eax
  5ca896:	0f 95 c0             	setne  al
  5ca899:	84 c0                	test   al,al
  5ca89b:	74 07                	je     5ca8a4
  5ca89d:	48 d1 a5 90 fd ff ff 	shl    QWORD PTR [rbp-0x270],1
  5ca8a4:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5ca8ab:	00
  5ca8ac:	0f 8e 3e 0a 00 00    	jle    5cb2f0
  5ca8b2:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5ca8b9:	74 16                	je     5ca8d1
  5ca8bb:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca8c2:	74 0d                	je     5ca8d1
  5ca8c4:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5ca8cb:	0f 85 1f 0a 00 00    	jne    5cb2f0
