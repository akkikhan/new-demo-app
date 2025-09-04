import { TestBed } from '@angular/core/testing';
import { HttpClientModule } from '@angular/common/http';
import { ClaimService } from './claim.service';
import { ClaimDto, CreateClaimDto, ClaimType, ClaimPriority } from '../api/api-types';

/**
 * REAL API INTEGRATION TESTS
 * These tests make actual HTTP calls to the running backend API
 * Run the backend API first: cd backend/ClaimDesk.API && dotnet run
 */
describe('ClaimService Real API Integration Tests', () => {
  let service: ClaimService;
  
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientModule], // Use real HTTP client
      providers: [ClaimService]
    });
    service = TestBed.inject(ClaimService);
  });

  // Skip these tests if API is not running
  describe('Live API Contract Validation', () => {
    it('should successfully call real API and validate response structure', async () => {
      try {
        const claims = await service.getAllClaims().toPromise();
        
        // Validate response is an array
        expect(Array.isArray(claims)).toBe(true);
        
        if (claims && claims.length > 0) {
          const claim = claims[0];
          
          // Validate all expected properties exist
          expect(claim.id).toBeDefined();
          expect(claim.claimNumber).toBeDefined();
          expect(claim.title).toBeDefined();
          expect(claim.status).toBeDefined();
          expect(claim.priority).toBeDefined();
          expect(claim.type).toBeDefined();
          expect(claim.amount).toBeDefined();
          expect(claim.createdAt).toBeDefined();
          expect(claim.updatedAt).toBeDefined();
          expect(claim.createdBy).toBeDefined();
          expect(claim.createdByEmail).toBeDefined();
          expect(claim.documentCount).toBeDefined();
          expect(claim.commentCount).toBeDefined();
          
          // Validate property types
          expect(typeof claim.id).toBe('number');
          expect(typeof claim.claimNumber).toBe('string');
          expect(typeof claim.title).toBe('string');
          expect(typeof claim.amount).toBe('number');
          expect(typeof claim.createdAt).toBe('string');
          expect(typeof claim.updatedAt).toBe('string');
          expect(typeof claim.createdBy).toBe('string');
          expect(typeof claim.createdByEmail).toBe('string');
          expect(typeof claim.documentCount).toBe('number');
          expect(typeof claim.commentCount).toBe('number');
          
          console.log('✅ API contract validation passed!');
          console.log('Sample claim structure:', claim);
        } else {
          console.log('✅ API returned empty array - structure is valid');
        }
      } catch (error) {
        // If API is not running, skip the test
        if (error && (error as any).status === 0) {
          pending('API is not running - start backend with: dotnet run');
        } else {
          // This is a real contract error!
          fail(`API contract validation failed: ${error}`);
        }
      }
    });

    it('should successfully create a claim and validate response', async () => {
      const newClaim: CreateClaimDto = {
        title: 'Integration Test Claim',
        description: 'This claim was created by integration test',
        type: ClaimType.Medical,
        priority: ClaimPriority.Medium,
        amount: 1500.00
      };

      try {
        const createdClaim = await service.createClaim(newClaim).toPromise();
        
        // Validate response structure
        expect(createdClaim).toBeDefined();
        expect(createdClaim?.id).toBeGreaterThan(0);
        expect(createdClaim?.claimNumber).toBeTruthy();
        expect(createdClaim?.title).toBe(newClaim.title);
        expect(createdClaim?.description).toBe(newClaim.description);
        expect(createdClaim?.type).toBe(newClaim.type);
        expect(createdClaim?.priority).toBe(newClaim.priority);
        expect(createdClaim?.amount).toBe(newClaim.amount);
        expect(createdClaim?.createdAt).toBeTruthy();
        expect(createdClaim?.updatedAt).toBeTruthy();
        expect(createdClaim?.createdBy).toBeTruthy();
        expect(createdClaim?.createdByEmail).toBeTruthy();
        
        console.log('✅ Create claim API contract validation passed!');
        console.log('Created claim:', createdClaim);
        
        // Cleanup - delete the test claim if possible
        // Note: Add delete method to service if needed
        
      } catch (error) {
        if (error && (error as any).status === 0) {
          pending('API is not running - start backend with: dotnet run');
        } else if (error && (error as any).status === 401) {
          pending('Authentication required - this test needs auth setup');
        } else {
          fail(`Create claim API validation failed: ${error}`);
        }
      }
    });

    it('should handle validation errors correctly', async () => {
      const invalidClaim: CreateClaimDto = {
        title: '', // Invalid - empty title
        description: 'Test',
        type: ClaimType.Medical,
        priority: ClaimPriority.Low,
        amount: -100 // Invalid - negative amount
      };

      try {
        await service.createClaim(invalidClaim).toPromise();
        fail('Should have received validation error for invalid claim');
      } catch (error) {
        if (error && (error as any).status === 0) {
          pending('API is not running - start backend with: dotnet run');
        } else if (error && (error as any).status === 401) {
          pending('Authentication required - this test needs auth setup');
        } else if (error && (error as any).status === 400) {
          // This is expected - validation error
          expect((error as any).status).toBe(400);
          console.log('✅ Validation error handling works correctly');
        } else {
          fail(`Unexpected error: ${error}`);
        }
      }
    });
  });

  describe('API Health Check', () => {
    it('should verify API is accessible', async () => {
      try {
        // Try to call the API
        await service.getAllClaims().toPromise();
        console.log('✅ Backend API is running and accessible');
      } catch (error) {
        if (error && (error as any).status === 0) {
          console.log('❌ Backend API is not running');
          console.log('Start the backend with: cd backend/ClaimDesk.API && dotnet run');
          pending('API is not running');
        } else {
          console.log('✅ Backend API is running (got response, even if error)');
        }
      }
    });
  });
});
